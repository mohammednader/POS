using MediatR;
using POS.Application.Modules.Dashboard.Dtos;
using POS.Domain.Entities.Customers;
using POS.Domain.Entities.Inventory;
using POS.Domain.Entities.Sales;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Dashboard.Queries.GetDashboardSummary;

public class GetDashboardSummaryQueryHandler(
    IGenericRepository<Order> orderRepo,
    IGenericRepository<Customer> customerRepo,
    IGenericRepository<Product> productRepo,
    IGenericRepository<StockBalance> stockRepo)
    : IRequestHandler<GetDashboardSummaryQuery, DashboardSummaryDto>
{
    public async Task<DashboardSummaryDto> Handle(GetDashboardSummaryQuery request, CancellationToken ct)
    {
        var today = DateTime.UtcNow.Date;
        var monthStart = new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var fourteenDaysAgo = today.AddDays(-13);

        var recentOrders = await orderRepo.FindAsync(o => o.CreatedAt >= fourteenDaysAgo, ct);
        var allOrders = recentOrders.Where(o => o.Status != OrderStatus.Voided).ToList();

        var todayOrders = allOrders.Where(o => o.CreatedAt >= today).ToList();
        var monthOrders = await orderRepo.FindAsync(o => o.CreatedAt >= monthStart && o.Status != OrderStatus.Voided, ct);

        var daily = Enumerable.Range(0, 14)
            .Select(i => today.AddDays(-13 + i))
            .Select(d =>
            {
                var matches = allOrders.Where(o => o.CreatedAt.Date == d).ToList();
                return new DailyPointDto(d, matches.Sum(o => o.TotalAmount), matches.Count);
            })
            .ToList();

        var topProducts = allOrders
            .SelectMany(o => o.Lines)
            .GroupBy(l => l.ProductName)
            .Select(g => new TopProductDto(g.Key, g.Sum(l => l.Quantity), g.Sum(l => l.LineTotal)))
            .OrderByDescending(t => t.Revenue)
            .Take(5)
            .ToList();

        var recent = allOrders
            .OrderByDescending(o => o.CreatedAt)
            .Take(8)
            .Select(o => new RecentOrderDto(o.Id, o.OrderNumber, o.TotalAmount, o.Status.ToString(), o.CreatedAt))
            .ToList();

        var totalCustomers = await customerRepo.CountAsync(null, ct);
        var totalProducts = await productRepo.CountAsync(p => p.IsActive, ct);

        var products = await productRepo.GetAllAsync(ct);
        var balances = await stockRepo.GetAllAsync(ct);
        var productBalance = balances
            .GroupBy(b => b.ProductId)
            .ToDictionary(g => g.Key, g => g.Sum(b => b.QuantityOnHand));
        var lowStock = products.Count(p => p.IsActive && p.ReorderPoint > 0
            && productBalance.GetValueOrDefault(p.Id, 0) <= p.ReorderPoint);

        return new DashboardSummaryDto(
            todayOrders.Sum(o => o.TotalAmount),
            todayOrders.Count,
            monthOrders.Sum(o => o.TotalAmount),
            monthOrders.Count,
            totalCustomers,
            totalProducts,
            lowStock,
            daily,
            topProducts,
            recent);
    }
}
