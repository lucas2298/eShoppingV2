using FluentValidation;

namespace Catalog.API.Products.DeleteProduct;

public class DeleteProductComamndValidator : AbstractValidator<DeleteProductComamnd>
{
    public DeleteProductComamndValidator()
    {
        RuleFor(c => c.Id).NotEmpty().WithMessage("Id is required");
    }
}
