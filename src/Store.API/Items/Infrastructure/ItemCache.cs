namespace Store.API.Items.Infrastructure;

/// <summary>
/// In-memory cache of items. Key is the item id, value is the item itself.
/// </summary>
public class ItemCache
{
    private readonly Lock _lock = new();
    private Dictionary<int, Item>? _items;

    /// <summary>Returns the cached items, loading them with <paramref name="loader"/> on first use.</summary>
    public IReadOnlyCollection<Item> GetAll(Func<IEnumerable<Item>> loader)
    {
        lock (_lock)
        {
            _items ??= loader().ToDictionary(i => i.Id);
            return _items.Values.ToArray();
        }
    }

    public void Clear()
    {
        lock (_lock)
        {
            _items = null;
        }
    }
}
