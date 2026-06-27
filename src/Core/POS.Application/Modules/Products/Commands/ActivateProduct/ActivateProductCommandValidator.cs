using FluentValidation;
namespace POS.Application.Modules.Products.Commands.ActivateProduct;
public class ActivateProductCommandValidator : AbstractValidator<ActivateProductCommand>
{
    public ActivateProductCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
    }
}
