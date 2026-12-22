using System.Runtime.CompilerServices;
using Microsoft.Extensions.Caching.Memory;

[assembly: InternalsVisibleTo("Store.Api.Tests")]

namespace Store.API.Items;

public static class ItemsEndpoints
{
    public const string CacheFlagKey = "Features:ItemsCache";
    public const string CacheKey = "items:all";

    public static IServiceCollection AddItems(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddSingleton<IItemStore, InMemoryItemStore>();
        return services;
    }

    public static IEndpointRouteBuilder MapItems(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/items");

        group.MapGet("/", (IItemStore store, IMemoryCache cache, IConfiguration config) =>
        {
            if (!config.GetValue<bool>(CacheFlagKey))
            {
                return store.GetAll();
            }

            return cache.GetOrCreate(CacheKey, entry =>
            {
                entry.Priority = CacheItemPriority.NeverRemove;
                return store.GetAll();
            })!;
        });

        group.MapPost("/", (ItemInput input, IItemStore store, IMemoryCache cache) =>
        {
            var item = store.Add(input);
            cache.Remove(CacheKey);
            return Results.Created($"/items/{item.Id}", item);
        });

        group.MapPut("/{id:int}", (int id, ItemInput input, IItemStore store, IMemoryCache cache) =>
        {
            if (!store.Update(id, input))
            {
                return Results.NotFound();
            }

            cache.Remove(CacheKey);
            return Results.NoContent();
        });

        group.MapDelete("/{id:int}", (int id, IItemStore store, IMemoryCache cache) =>
        {
            if (!store.Delete(id))
            {
                return Results.NotFound();
            }

            cache.Remove(CacheKey);
            return Results.NoContent();
        });

        return app;
    }
}
