namespace Store.API.Items;

public sealed class InMemoryItemStore : IItemStore
{
    private readonly object _lock = new();
    private readonly SortedDictionary<int, Item> _items = new();
    private int _nextId;

    public IReadOnlyList<Item> GetAll()
    {
        lock (_lock)
        {
            return _items.Values.ToList();
        }
    }

    public Item Add(ItemInput input)
    {
        lock (_lock)
        {
            var item = new Item(++_nextId, input.Name, input.Price);
            _items[item.Id] = item;
            return item;
        }
    }

    public bool Update(int id, ItemInput input)
    {
        lock (_lock)
        {
            if (!_items.ContainsKey(id))
            {
                return false;
            }

            _items[id] = new Item(id, input.Name, input.Price);
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            return _items.Remove(id);
        }
    }
}
