using System.Collections.Concurrent;

namespace Store.API.Items;

public sealed class InMemoryItemStore : IItemStore
{
    private readonly ConcurrentDictionary<int, Item> _items = new();
    private int _nextId;

    public IReadOnlyList<Item> GetAll() => _items.Values.OrderBy(i => i.Id).ToList();

    public Item Add(ItemInput input)
    {
        var item = new Item(Interlocked.Increment(ref _nextId), input.Name, input.Price);
        _items[item.Id] = item;
        return item;
    }

    public bool Update(int id, ItemInput input) =>
        _items.TryGetValue(id, out var existing) &&
        _items.TryUpdate(id, new Item(id, input.Name, input.Price), existing);

    public bool Delete(int id) => _items.TryRemove(id, out _);
}
