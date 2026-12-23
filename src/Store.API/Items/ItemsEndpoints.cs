using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Store.Api.Tests")]

namespace Store.API.Items;

public static class ItemsEndpoints
{
    public static IServiceCollection AddItems(this IServiceCollection services)
    {
        services.AddSingleton<IItemStore, InMemoryItemStore>();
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
