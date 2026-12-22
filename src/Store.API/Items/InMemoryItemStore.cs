namespace Store.API.Items;

public class InMemoryItemStore : IItemStore
{
    private readonly Lock _lock = new();
    private readonly List<Item> _items =
    [
        new(1, "Keyboard", 49.90m),
        new(2, "Mouse", 19.90m),
        new(3, "Monitor", 199.00m)
    ];

    public IReadOnlyCollection<Item> GetAll()
    {
        lock (_lock)
        {
            return _items.ToArray();
        }
    }

    public Item Add(string name, decimal price)
    {
        lock (_lock)
        {
            var item = new Item(_items.Count == 0 ? 1 : _items.Max(i => i.Id) + 1, name, price);
            _items.Add(item);
            return item;
        }
    }
}
