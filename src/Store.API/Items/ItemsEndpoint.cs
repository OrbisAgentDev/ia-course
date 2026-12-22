using Store.API.Items.Infrastructure;

namespace Store.API.Items;

public record CreateItemRequest(string Name, decimal Price);

public static class ItemsEndpoint
{
    public static readonly TimeSpan CacheWindow = TimeSpan.FromSeconds(30);

    public static IServiceCollection AddItems(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddSingleton<IItemStore, InMemoryItemStore>();
        services.AddSingleton(sp => new ItemCache(
            sp.GetRequiredService<IItemStore>(), sp.GetRequiredService<TimeProvider>(), CacheWindow));
        return services;
    }

    public static IEndpointRouteBuilder MapItems(this IEndpointRouteBuilder app)
    {
        app.MapGet("/items", (ItemCache cache) => Results.Ok(cache.GetAll()))
            .WithName("GetItems");

        app.MapPost("/items", (CreateItemRequest request, ItemCache cache) =>
            {
                var item = cache.Add(request.Name, request.Price);
                return Results.Created($"/items/{item.Id}", item);
            })
            .WithName("CreateItem");
        return app;
    }
}
