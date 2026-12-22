namespace Store.API.Items;

public record Item(int Id, string Name, decimal Price);

public record ItemInput(string Name, decimal Price);
