using FluentValidation;
namespace POS.Application.Modules.Sales.Commands.CloseShift;
public class CloseShiftCommandValidator : AbstractValidator<CloseShiftCommand>
{
    public CloseShiftCommandValidator()
    {
        RuleFor(x => x.ShiftId).NotEmpty();
        RuleFor(x => x.ClosingCash).GreaterThanOrEqualTo(0);
    }
}
