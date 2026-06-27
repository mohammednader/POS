using MediatR;
using POS.Domain.Entities.Sales;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;
namespace POS.Application.Modules.Reporting.Queries.GetDailyReport;
public class GetDailyReportQueryHandler(
    IGenericRepository<Order> orderRepo,
    IGenericRepository<ShiftSession> shiftRepo)
    : IRequestHandler<GetDailyReportQuery, DailyReportDto>
{
    public async Task<DailyReportDto> Handle(GetDailyReportQuery request, CancellationToken ct)
    {
        var start = request.Date.Date;
        var end = start.AddDays(1);

        var orders = await orderRepo.FindAsync(o =>
            o.WarehouseId == request.WarehouseId &&
            o.CreatedAt >= start && o.CreatedAt < end &&
            o.Status == OrderStatus.Closed, ct);

        var shifts = await shiftRepo.FindAsync(s =>
            s.WarehouseId == request.WarehouseId &&
            s.OpenedAt >= start && s.OpenedAt < end, ct);

        var totalSales = orders.Sum(o => o.TotalAmount);
        var totalCash = orders.SelectMany(o => o.Payments)
            .Where(p => p.Method == PaymentMethod.Cash).Sum(p => p.Amount);
        var totalCard = orders.SelectMany(o => o.Payments)
            .Where(p => p.Method == PaymentMethod.Card).Sum(p => p.Amount);
        var totalCredit = orders.SelectMany(o => o.Payments)
            .Where(p => p.Method == PaymentMethod.Credit).Sum(p => p.Amount);

        var openingFloat = shifts.FirstOrDefault()?.OpeningFloat ?? 0;
        var closingCash = shifts.LastOrDefault()?.ClosingCash ?? 0;
        var expectedCash = openingFloat + totalCash;
        var cashVariance = closingCash - expectedCash;

        var topProducts = orders.SelectMany(o => o.Lines)
            .GroupBy(l => l.ProductName)
            .Select(g => new TopProductDto(g.Key, g.Sum(l => l.Quantity), g.Sum(l => l.LineTotal)))
            .OrderByDescending(p => p.Revenue)
            .Take(10)
            .ToList();

        return new DailyReportDto(
            request.Date, request.WarehouseId,
            totalSales, totalCash, totalCard, totalCredit,
            orders.Sum(o => o.DiscountAmount),
            orders.Sum(o => o.TaxAmount),
            0m, 0m, openingFloat, closingCash, cashVariance, topProducts);
    }
}
