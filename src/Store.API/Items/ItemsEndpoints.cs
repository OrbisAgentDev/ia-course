using System.Runtime.CompilerServices;
using Store.API.Items.Infrastructure;

[assembly: InternalsVisibleTo("Store.Api.Tests")]

namespace Store.API.Items;

public static class ItemsEndpoints
{
    internal const string BackingStoreKey = "items-backing-store";

    public static IServiceCollection AddItems(this IServiceCollection services)
    {
        services.AddKeyedSingleton<IItemStore, InMemoryItemStore>(BackingStoreKey);
        services.AddSingleton<IItemStore>(sp =>
            new CachingItemStore(sp.GetRequiredKeyedService<IItemStore>(BackingStoreKey)));
        return services;
    }

    public static IEndpointRouteBuilder MapItems(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/items");

        group.MapGet("/", (IItemStore store) => store.GetAll());

        group.MapPost("/", (ItemInput input, IItemStore store) =>
        {
            var item = store.Add(input);
            return Results.Created($"/items/{item.Id}", item);
        });

        group.MapPut("/{id:int}", (int id, ItemInput input, IItemStore store) =>
            store.Update(id, input) ? Results.NoContent() : Results.NotFound());

        group.MapDelete("/{id:int}", (int id, IItemStore store) =>
            store.Delete(id) ? Results.NoContent() : Results.NotFound());

        return app;
    }
}
