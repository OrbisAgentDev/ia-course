namespace Store.API.Items;

public interface IItemStore
{
    IReadOnlyCollection<Item> GetAll();

    Item Add(string name, decimal price);
}
