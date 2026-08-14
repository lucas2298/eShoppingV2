using MediatR;

namespace Catalog.API.Products.GetProductByCategory;

public record GetProductByCategoryQuery(string Category) : IQuery<GetProductByCategoryResult>;

public record GetProductByCategoryResult(IEnumerable<Product> Products);

public class GetProductByCategoryHandler(IDocumentSession session)
    : IRequestHandler<GetProductByCategoryQuery, GetProductByCategoryResult>
{
    public async Task<GetProductByCategoryResult> Handle(
        GetProductByCategoryQuery request,
        CancellationToken cancellationToken)
    {
        var products = await session.Query<Product>()
            .Where(c => c.Category.Contains(request.Category))
            .ToListAsync(token: cancellationToken);
        return new GetProductByCategoryResult(products);
    }
}