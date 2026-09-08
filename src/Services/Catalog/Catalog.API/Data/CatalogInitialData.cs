using Marten.Schema;

namespace Catalog.API.Data;

public class CatalogInitialData : IInitialData
{
    public async Task Populate(IDocumentStore store, CancellationToken cancellation)
    {
        await using var session = store.LightweightSession();
        
        if (await session.Query<Product>().AnyAsync(cancellation))
            return;

        session.Store(Get());
        await session.SaveChangesAsync(cancellation);
    }

    private static IEnumerable<Product> Get()
    {
        var list = new List<Product>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Product 1",
                Category = ["Category 1"],
                Description = "Description 1",
                ImageFile = "product-1.png",
                Price = 10.0m
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Product 2",
                Category = ["Category 2"],
                Description = "Description 2",
                ImageFile = "product-2.png",
                Price = 20.0m
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = "Product 3",
                Category = ["Category 3"],
                Description = "Description 3",
                ImageFile = "product-3.png",
                Price = 30.0m
            }
        };

        return list;
    }
}