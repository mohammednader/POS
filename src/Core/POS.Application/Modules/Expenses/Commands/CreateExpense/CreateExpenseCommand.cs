using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Expenses.Commands.CreateExpense;

public record CreateExpenseCommand(
    string Category,
    decimal Amount,
    PaymentMethod PaymentMethod,
    DateTime ExpenseDate,
    string? CostCenter = null,
    string? AttachmentUrl = null,
    string? Notes = null) : IRequest<Guid>;
