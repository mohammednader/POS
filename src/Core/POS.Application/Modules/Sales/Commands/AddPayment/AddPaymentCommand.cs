using MediatR;
using POS.Domain.Enums;
namespace POS.Application.Modules.Sales.Commands.AddPayment;
public record AddPaymentCommand(
    Guid OrderId,
    PaymentMethod Method,
    decimal Amount,
    string? Reference = null
) : IRequest<Unit>;
