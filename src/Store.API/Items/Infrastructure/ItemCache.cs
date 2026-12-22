namespace Store.API.Items.Infrastructure;

/// <summary>
/// In-memory cache of items for a fixed time window. Key is the item id, value is the item itself.
/// </summary>
public class ItemCache(IItemStore store, TimeProvider clock, TimeSpan window)
{
    private readonly Lock _lock = new();
    private Dictionary<int, Item>? _items;
    private DateTimeOffset _expiresAt;

    public IReadOnlyCollection<Item> GetAll()
    {
        lock (_lock)
        {
            if (_items is null || clock.GetUtcNow() >= _expiresAt)
            {
                _items = store.GetAll().ToDictionary(i => i.Id);
                _expiresAt = clock.GetUtcNow() + window;
            }

            return _items.Values.ToArray();
        }
    }

    /// <summary>Adds the item to the store and to the cached dictionary so reads in the same window see it.</summary>
    public Item Add(string name, decimal price)
    {
        lock (_lock)
        {
            var item = store.Add(name, price);
            if (_items is not null)
            {
                _items[item.Id] = item;
            }

            return item;
        }
    }
}
