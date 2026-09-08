namespace Catalog.API.Products.DeleteProduct;

public record DeleteProductComamnd(Guid Id) : ICommand<DeleteProductResult>;