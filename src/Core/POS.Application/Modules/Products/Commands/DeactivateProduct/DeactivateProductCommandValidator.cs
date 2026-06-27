using FluentValidation;
namespace POS.Application.Modules.Products.Commands.DeactivateProduct;
public class DeactivateProductCommandValidator : AbstractValidator<DeactivateProductCommand>
{
    public DeactivateProductCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
    }
}
