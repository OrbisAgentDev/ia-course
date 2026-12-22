using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Store.API.Items;

namespace Store.Api.Tests.Items;

public class ItemsEndpointsTests
{
    private sealed class CountingStore : IItemStore
    {
        private readonly InMemoryItemStore _inner = new();

        public int GetAllCalls { get; private set; }

        public IReadOnlyList<Item> GetAll()
        {
            GetAllCalls++;
            return _inner.GetAll();
        }

        public Item Add(ItemInput input) => _inner.Add(input);

        public bool Update(int id, ItemInput input) => _inner.Update(id, input);

        public bool Delete(int id) => _inner.Delete(id);
    }

    private static async Task<(WebApplication App, HttpClient Client, CountingStore Store)> StartAsync(bool cacheOn)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            [ItemsEndpoints.FlagKey] = cacheOn.ToString()
        });
        builder.Services.AddItems();
        var store = new CountingStore();
        builder.Services.AddSingleton<IItemStore>(store);

        var app = builder.Build();
        app.MapItems();
        await app.StartAsync();
        return (app, app.GetTestClient(), store);
    }

    private static readonly ItemInput Apple = new("Apple", 1.5m);

    [Fact]
    public async Task Get_WithFlagOn_ReadsStoreOnce()
    {
        var (app, client, store) = await StartAsync(true);
        await using var _ = app;

        await client.GetAsync("/items");
        await client.GetAsync("/items");

        Assert.Equal(1, store.GetAllCalls);
    }

    [Fact]
    public async Task Get_WithFlagOff_ReadsStoreTwice()
    {
        var (app, client, store) = await StartAsync(false);
        await using var _ = app;

        await client.GetAsync("/items");
        await client.GetAsync("/items");

        Assert.Equal(2, store.GetAllCalls);
    }

    [Fact]
    public async Task Post_Returns201WithCreatedItem()
    {
        var (app, client, _) = await StartAsync(true);
        await using var _ = app;

        var response = await client.PostAsJsonAsync("/items", Apple);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var item = await response.Content.ReadFromJsonAsync<Item>();
        Assert.Equal(new Item(1, "Apple", 1.5m), item);
    }

    [Fact]
    public async Task Post_WithFlagOn_InvalidatesCache()
    {
        var (app, client, store) = await StartAsync(true);
        await using var _ = app;

        var before = await client.GetFromJsonAsync<List<Item>>("/items");
        await client.PostAsJsonAsync("/items", Apple);
        var after = await client.GetFromJsonAsync<List<Item>>("/items");

        Assert.Empty(before!);
        Assert.Single(after!);
        Assert.Equal(2, store.GetAllCalls);
    }

    [Fact]
    public async Task Put_WithFlagOn_InvalidatesCache()
    {
        var (app, client, store) = await StartAsync(true);
        await using var _ = app;
        await client.PostAsJsonAsync("/items", Apple);

        await client.GetAsync("/items");
        var put = await client.PutAsJsonAsync("/items/1", new ItemInput("Pear", 2m));
        var after = await client.GetFromJsonAsync<List<Item>>("/items");

        Assert.Equal(HttpStatusCode.NoContent, put.StatusCode);
        Assert.Equal(new Item(1, "Pear", 2m), Assert.Single(after!));
        Assert.Equal(2, store.GetAllCalls);
    }

    [Fact]
    public async Task Delete_WithFlagOn_InvalidatesCache()
    {
        var (app, client, store) = await StartAsync(true);
        await using var _ = app;
        await client.PostAsJsonAsync("/items", Apple);

        await client.GetAsync("/items");
        var delete = await client.DeleteAsync("/items/1");
        var after = await client.GetFromJsonAsync<List<Item>>("/items");

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Empty(after!);
        Assert.Equal(2, store.GetAllCalls);
    }

    [Fact]
    public async Task Put_UnknownId_Returns404AndKeepsCache()
    {
        var (app, client, store) = await StartAsync(true);
        await using var _ = app;

        await client.GetAsync("/items");
        var put = await client.PutAsJsonAsync("/items/99", Apple);
        await client.GetAsync("/items");

        Assert.Equal(HttpStatusCode.NotFound, put.StatusCode);
        Assert.Equal(1, store.GetAllCalls);
    }

    [Fact]
    public async Task Delete_UnknownId_Returns404AndKeepsCache()
    {
        var (app, client, store) = await StartAsync(true);
        await using var _ = app;

        await client.GetAsync("/items");
        var delete = await client.DeleteAsync("/items/99");
        await client.GetAsync("/items");

        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(1, store.GetAllCalls);
    }
}
