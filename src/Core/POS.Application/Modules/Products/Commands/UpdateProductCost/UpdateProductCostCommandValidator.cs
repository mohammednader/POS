using FluentValidation;
namespace POS.Application.Modules.Products.Commands.UpdateProductCost;
public class UpdateProductCostCommandValidator : AbstractValidator<UpdateProductCostCommand>
{
    public UpdateProductCostCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.NewCost).GreaterThanOrEqualTo(0);
    }
}
