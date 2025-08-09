using Microsoft.Extensions.Caching.Hybrid;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();

builder.Services.AddStackExchangeRedisCache(opts =>
{
    opts.Configuration = "localhost:6379";
    opts.InstanceName = "ShopAPI";
});

builder.Services.AddHybridCache(opts =>
{
    opts.DefaultEntryOptions = new HybridCacheEntryOptions
    {
        Expiration = TimeSpan.FromMinutes(5)
    };
});

var app = builder.Build();

app.MapGet("/products/{id}", async (string id, HybridCache cache) =>
{
    var cacheKey = $"product::{id}";

    var product = await cache.GetOrCreateAsync(
        cacheKey,
        async (CancellationToken ct) =>
        {
            Console.WriteLine("Getting product from DB");

            await Task.Delay(1000, ct);

            return new Product(id, $"Product {id}", 50m);
        });

    return Results.Ok(product);
});

app.MapPut("/products", async (Product product, HybridCache cache) =>
{
    await Task.Delay(1000);

    var cacheKey = $"product::{product.Id}";

    await cache.RemoveAsync(cacheKey);

    return Results.NoContent();
});

app.Run();

record Product(string Id, string Name, decimal Price);
