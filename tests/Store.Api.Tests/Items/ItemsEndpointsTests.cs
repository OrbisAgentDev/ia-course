using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Store.API.Items;

namespace Store.Api.Tests.Items;

public class ItemsEndpointsTests
{
    private sealed class CountingStore(IItemStore inner) : IItemStore
    {
        public IItemStore Inner => inner;

        public int GetAllCalls;

        public IReadOnlyList<Item> GetAll()
        {
            Interlocked.Increment(ref GetAllCalls);
            return inner.GetAll();
        }

        public Item Add(ItemInput input) => inner.Add(input);

        public bool Update(int id, ItemInput input) => inner.Update(id, input);

        public bool Delete(int id) => inner.Delete(id);
    }

    private static (HttpClient Client, CountingStore Store, WebApplicationFactory<Program> Factory) Create()
    {
        var store = new CountingStore(new InMemoryItemStore());
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.ConfigureServices(s => s.AddKeyedSingleton<IItemStore>(ItemsEndpoints.BackingStoreKey, store));
        });
        return (factory.CreateClient(), store, factory);
    }

    private static async Task<List<Item>> GetItems(HttpClient client) =>
        (await client.GetFromJsonAsync<List<Item>>("/items"))!;

    [Fact]
    public async Task Post_Returns201WithCreatedItem()
    {
        var (client, _, factory) = Create();
        using var _f = factory;
        var response = await client.PostAsJsonAsync("/items", new ItemInput("Pen", 1.5m));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var item = await response.Content.ReadFromJsonAsync<Item>();
        Assert.NotNull(item);
        Assert.Equal("Pen", item.Name);
        Assert.Equal(1.5m, item.Price);
        Assert.True(item.Id > 0);
    }

    [Fact]
    public async Task Post_IsVisibleOnNextGet()
    {
        var (client, store, factory) = Create();
        using var _ = factory;
        Assert.Empty(await GetItems(client));
        await client.PostAsJsonAsync("/items", new ItemInput("Pen", 1m));
        var items = await GetItems(client);
        Assert.Single(items);
        Assert.Equal(1, store.GetAllCalls);
    }

    [Fact]
    public async Task Get_ServedFromCache_DoesNotCallStoreAndIsIdentical()
    {
        var (client, store, factory) = Create();
        using var _ = factory;
        await client.PostAsJsonAsync("/items", new ItemInput("Pen", 1m));
        var first = await client.GetStringAsync("/items");
        var calls = store.GetAllCalls;
        var second = await client.GetStringAsync("/items");
        Assert.Equal(first, second);
        Assert.Equal(calls, store.GetAllCalls);
    }

    [Fact]
    public async Task Post_StoresInStoreAndCache_NextGetSkipsStore()
    {
        var (client, store, factory) = Create();
        using var _ = factory;
        Assert.Empty(await GetItems(client));
        var calls = store.GetAllCalls;
        await client.PostAsJsonAsync("/items", new ItemInput("Pen", 1m));
        Assert.Equal(calls, store.GetAllCalls);
        Assert.Single(await GetItems(client));
        Assert.Equal(calls, store.GetAllCalls);
        Assert.Single(store.Inner.GetAll());
    }

    [Fact]
    public async Task Put_IsVisibleOnNextGet()
    {
        var (client, store, factory) = Create();
        using var _ = factory;
        var created = (await (await client.PostAsJsonAsync("/items", new ItemInput("Pen", 1m)))
            .Content.ReadFromJsonAsync<Item>())!;
        Assert.Equal("Pen", (await GetItems(client)).Single().Name);
        var put = await client.PutAsJsonAsync($"/items/{created.Id}", new ItemInput("Pencil", 2m));
        Assert.Equal(HttpStatusCode.NoContent, put.StatusCode);
        var items = await GetItems(client);
        Assert.Equal("Pencil", items.Single().Name);
        Assert.Equal(1, store.GetAllCalls);
    }

    [Fact]
    public async Task Delete_IsVisibleOnNextGet()
    {
        var (client, store, factory) = Create();
        using var _ = factory;
        var created = (await (await client.PostAsJsonAsync("/items", new ItemInput("Pen", 1m)))
            .Content.ReadFromJsonAsync<Item>())!;
        Assert.Single(await GetItems(client));
        var del = await client.DeleteAsync($"/items/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, del.StatusCode);
        Assert.Empty(await GetItems(client));
        Assert.Equal(1, store.GetAllCalls);
    }
}
