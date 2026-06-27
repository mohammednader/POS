using MediatR;
using POS.Domain.Enums;

namespace POS.Application.Modules.Expenses.Queries.GetExpenses;

public record GetExpenseByIdQuery(Guid Id) : IRequest<ExpenseDto?>;
public record GetExpensesByDateRangeQuery(DateTime FromDate, DateTime ToDate, string? Category = null, string? CostCenter = null)
    : IRequest<IReadOnlyList<ExpenseDto>>;
public record GetExpensesSummaryByCategoryQuery(DateTime FromDate, DateTime ToDate)
    : IRequest<IReadOnlyList<ExpenseCategorySummaryDto>>;

public record ExpenseDto(
    Guid Id, string Category, string? CostCenter, decimal Amount,
    PaymentMethod PaymentMethod, string? AttachmentUrl, string? Notes, DateTime ExpenseDate);

public record ExpenseCategorySummaryDto(string Category, decimal TotalAmount, int Count);
