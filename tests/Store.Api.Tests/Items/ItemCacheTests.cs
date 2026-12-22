using Store.API.Items;
using Store.API.Items.Infrastructure;

namespace Store.Api.Tests.Items;

public class ItemCacheTests
{
    [Fact]
    public void GetAll_LoadsOnce_AndServesFromCache()
    {
        var cache = new ItemCache();
        var calls = 0;
        IEnumerable<Item> Loader()
        {
            calls++;
            return [new Item(1, "A", 1m), new Item(2, "B", 2m)];
        }

        Assert.Equal(2, cache.GetAll(Loader).Count);
        Assert.Equal(2, cache.GetAll(Loader).Count);
        Assert.Equal(1, calls);
    }

    [Fact]
    public void Clear_ForcesReload()
    {
        var cache = new ItemCache();
        var calls = 0;
        IEnumerable<Item> Loader()
        {
            calls++;
            return [new Item(1, "A", 1m)];
        }

        cache.GetAll(Loader);
        cache.Clear();
        cache.GetAll(Loader);
        Assert.Equal(2, calls);
    }
}
