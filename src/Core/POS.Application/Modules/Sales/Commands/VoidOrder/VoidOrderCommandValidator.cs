using FluentValidation;
namespace POS.Application.Modules.Sales.Commands.VoidOrder;
public class VoidOrderCommandValidator : AbstractValidator<VoidOrderCommand>
{
    public VoidOrderCommandValidator()
    {
        RuleFor(x => x.OrderId).NotEmpty();
        RuleFor(x => x.Reason).NotEmpty().MinimumLength(3);
    }
}
