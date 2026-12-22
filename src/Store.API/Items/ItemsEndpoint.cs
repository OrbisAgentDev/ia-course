using Store.API.Items.Infrastructure;

namespace Store.API.Items;

public static class ItemsEndpoint
{
    private static IEnumerable<Item> LoadItems() =>
    [
        new(1, "Keyboard", 49.90m),
        new(2, "Mouse", 19.90m),
        new(3, "Monitor", 199.00m)
    ];

    public static IServiceCollection AddItems(this IServiceCollection services) =>
        services.AddSingleton<ItemCache>();

    public static IEndpointRouteBuilder MapItems(this IEndpointRouteBuilder app)
    {
        app.MapGet("/items", (ItemCache cache) => Results.Ok(cache.GetAll(LoadItems)))
            .WithName("GetItems");
        return app;
    }
}
