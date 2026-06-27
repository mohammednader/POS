using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Expenses.Queries.GetExpenses;

internal static class ExpenseMapper
{
    public static ExpenseDto ToDto(Expense e) =>
        new(e.Id, e.Category, e.CostCenter, e.Amount, e.PaymentMethod,
            e.AttachmentUrl, e.Notes, e.ExpenseDate);
}

public class GetExpenseByIdQueryHandler(IGenericRepository<Expense> repo)
    : IRequestHandler<GetExpenseByIdQuery, ExpenseDto?>
{
    public async Task<ExpenseDto?> Handle(GetExpenseByIdQuery request, CancellationToken ct)
    {
        var e = await repo.GetByIdAsync(request.Id, ct);
        return e is null ? null : ExpenseMapper.ToDto(e);
    }
}

public class GetExpensesByDateRangeQueryHandler(IGenericRepository<Expense> repo)
    : IRequestHandler<GetExpensesByDateRangeQuery, IReadOnlyList<ExpenseDto>>
{
    public async Task<IReadOnlyList<ExpenseDto>> Handle(GetExpensesByDateRangeQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(e =>
            e.ExpenseDate >= request.FromDate && e.ExpenseDate <= request.ToDate &&
            (request.Category == null || e.Category == request.Category) &&
            (request.CostCenter == null || e.CostCenter == request.CostCenter), ct);
        return list.OrderByDescending(e => e.ExpenseDate).Select(ExpenseMapper.ToDto).ToList();
    }
}

public class GetExpensesSummaryByCategoryQueryHandler(IGenericRepository<Expense> repo)
    : IRequestHandler<GetExpensesSummaryByCategoryQuery, IReadOnlyList<ExpenseCategorySummaryDto>>
{
    public async Task<IReadOnlyList<ExpenseCategorySummaryDto>> Handle(GetExpensesSummaryByCategoryQuery request, CancellationToken ct)
    {
        var list = await repo.FindAsync(e =>
            e.ExpenseDate >= request.FromDate && e.ExpenseDate <= request.ToDate, ct);

        return list.GroupBy(e => e.Category)
            .Select(g => new ExpenseCategorySummaryDto(g.Key, g.Sum(e => e.Amount), g.Count()))
            .OrderByDescending(s => s.TotalAmount)
            .ToList();
    }
}
