namespace Store.API.Items.Infrastructure;

/// <summary>
/// In-memory, write-through cache in front of an <see cref="IItemStore"/>.
/// Reads are served from an immutable snapshot; writes go to the inner store
/// first and then update the snapshot, so the cache never diverges from it.
/// </summary>
public sealed class CachingItemStore(IItemStore inner) : IItemStore
{
    private readonly object _lock = new();
    private IReadOnlyList<Item>? _snapshot;

    public IReadOnlyList<Item> GetAll()
    {
        lock (_lock)
        {
            return _snapshot ??= inner.GetAll();
        }
    }

    public Item Add(ItemInput input)
    {
        lock (_lock)
        {
            var item = inner.Add(input);
            if (_snapshot is not null)
            {
                _snapshot = _snapshot.Append(item).OrderBy(i => i.Id).ToList();
            }
            else
            {
                _snapshot = inner.GetAll();
            }

            return item;
        }
    }

    public bool Update(int id, ItemInput input)
    {
        lock (_lock)
        {
            if (!inner.Update(id, input))
            {
                return false;
            }

            if (_snapshot is not null)
            {
                _snapshot = _snapshot.Select(i => i.Id == id ? new Item(id, input.Name, input.Price) : i).ToList();
            }

            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            if (!inner.Delete(id))
            {
                return false;
            }

            if (_snapshot is not null)
            {
                _snapshot = _snapshot.Where(i => i.Id != id).ToList();
            }

            return true;
        }
    }
}
