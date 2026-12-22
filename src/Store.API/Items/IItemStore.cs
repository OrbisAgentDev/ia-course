namespace Store.API.Items;

public interface IItemStore
{
    IReadOnlyList<Item> GetAll();

    Item Add(ItemInput input);

    bool Update(int id, ItemInput input);

    bool Delete(int id);
}
