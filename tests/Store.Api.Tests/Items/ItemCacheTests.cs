using Microsoft.Extensions.Time.Testing;
using Store.API.Items;
using Store.API.Items.Infrastructure;

namespace Store.Api.Tests.Items;

public class ItemCacheTests
{
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(30);

    private sealed class CountingStore : IItemStore
    {
        private readonly InMemoryItemStore _inner = new();
        public int GetAllCalls { get; private set; }

        public IReadOnlyCollection<Item> GetAll()
        {
            GetAllCalls++;
            return _inner.GetAll();
        }

        public Item Add(string name, decimal price) => _inner.Add(name, price);
    }

    private static (ItemCache Cache, CountingStore Store, FakeTimeProvider Clock) Create()
    {
        var store = new CountingStore();
        var clock = new FakeTimeProvider();
        return (new ItemCache(store, clock, Window), store, clock);
    }

    [Fact]
    public void TwoGets_InsideWindow_CallStoreOnce()
    {
        var (cache, store, clock) = Create();
        cache.GetAll();
        clock.Advance(Window - TimeSpan.FromSeconds(1));
        cache.GetAll();
        Assert.Equal(1, store.GetAllCalls);
    }

    [Fact]
    public void PostThenGet_InsideWindow_ReturnsNewItem()
    {
        var (cache, store, _) = Create();
        cache.GetAll();
        var added = cache.Add("Webcam", 59m);
        Assert.Contains(added, cache.GetAll());
        Assert.Equal(1, store.GetAllCalls);
    }

    [Fact]
    public void GetAfterWindow_CallsStoreAgain()
    {
        var (cache, store, clock) = Create();
        cache.GetAll();
        clock.Advance(Window);
        cache.GetAll();
        Assert.Equal(2, store.GetAllCalls);
    }
}
