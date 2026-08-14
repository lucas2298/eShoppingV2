namespace Catalog.API.Products.DeleteProduct;

public record DeleteProductComamnd(Guid Id) : ICommand<DeleteProductResult>;

public record DeleteProductResult(bool IsSuccess);

public class DeleteProductHandler(
    IDocumentSession session) : ICommandHandler<DeleteProductComamnd, DeleteProductResult>
{
    public async Task<DeleteProductResult> Handle(DeleteProductComamnd request, CancellationToken cancellationToken)
    {
        session.Delete<Product>(request.Id);
        await session.SaveChangesAsync(cancellationToken);
        return new DeleteProductResult(true);
    }
}