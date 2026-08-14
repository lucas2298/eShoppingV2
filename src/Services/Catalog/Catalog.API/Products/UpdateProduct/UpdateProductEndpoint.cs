using MediatR;

namespace Catalog.API.Products.UpdateProduct;

public record UpdateProductResponse(bool IsSuccess);

public class UpdateProductEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPut("/products", async (UpdateProductCommand request, ISender sender) =>
            {
                var result = await sender.Send(request);
                return Results.Ok(result.Adapt<UpdateProductResponse>());
            })
            .WithName("UpdateProduct")
            .Produces<UpdateProductResponse>()
            .ProducesProblem(StatusCodes.Status400BadRequest);
    }
}