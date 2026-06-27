using FluentValidation;
namespace POS.Application.Modules.Sales.Commands.CreateOrder;
public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.ShiftSessionId).NotEmpty();
        RuleFor(x => x.WarehouseId).NotEmpty();
        RuleFor(x => x.SalesChannel).NotEmpty().MaximumLength(50);
    }
}
