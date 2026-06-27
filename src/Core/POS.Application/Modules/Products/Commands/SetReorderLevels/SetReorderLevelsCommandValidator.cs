using FluentValidation;
namespace POS.Application.Modules.Products.Commands.SetReorderLevels;
public class SetReorderLevelsCommandValidator : AbstractValidator<SetReorderLevelsCommand>
{
    public SetReorderLevelsCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.ReorderPoint).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Min).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Max).GreaterThanOrEqualTo(0);
    }
}
