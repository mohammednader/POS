using MediatR;
using POS.Domain.Entities.Finance;
using POS.Domain.Entities.Inventory;
using POS.Domain.Entities.Sales;
using POS.Domain.Enums;
using POS.Domain.Interfaces.Repositories;

namespace POS.Application.Modules.Reporting.Queries.GetAnalytics;

public class GetSalesByCategoryQueryHandler(
    IGenericRepository<Order> orderRepo,
    IGenericRepository<Product> productRepo,
    IGenericRepository<Category> categoryRepo)
    : IRequestHandler<GetSalesByCategoryQuery, IReadOnlyList<CategorySalesDto>>
{
    public async Task<IReadOnlyList<CategorySalesDto>> Handle(GetSalesByCategoryQuery request, CancellationToken ct)
    {
        var orders = await orderRepo.FindAsync(o =>
            o.WarehouseId == request.WarehouseId &&
            o.CreatedAt >= request.FromDate && o.CreatedAt <= request.ToDate &&
            o.Status == OrderStatus.Closed, ct);

        var products = await productRepo.GetAllAsync(ct);
        var categories = await categoryRepo.GetAllAsync(ct);

        var productLookup = products.ToDictionary(p => p.Id, p => p.CategoryId);
        var categoryLookup = categories.ToDictionary(c => c.Id, c => c.Name);

        var lines = orders.SelectMany(o => o.Lines);

        return lines
            .Where(l => productLookup.ContainsKey(l.ProductId))
            .GroupBy(l => productLookup[l.ProductId])
            .Select(g => new CategorySalesDto(
                g.Key,
                categoryLookup.GetValueOrDefault(g.Key, "Unknown"),
                g.Sum(l => l.Quantity),
                g.Sum(l => l.LineTotal)))
            .OrderByDescending(c => c.TotalRevenue)
            .ToList();
    }
}

public class GetSalesByPaymentMethodQueryHandler(IGenericRepository<Order> orderRepo)
    : IRequestHandler<GetSalesByPaymentMethodQuery, IReadOnlyList<PaymentMethodSummaryDto>>
{
    public async Task<IReadOnlyList<PaymentMethodSummaryDto>> Handle(GetSalesByPaymentMethodQuery request, CancellationToken ct)
    {
        var orders = await orderRepo.FindAsync(o =>
            o.WarehouseId == request.WarehouseId &&
            o.CreatedAt >= request.FromDate && o.CreatedAt <= request.ToDate &&
            o.Status == OrderStatus.Closed, ct);

        return orders.SelectMany(o => o.Payments)
            .GroupBy(p => p.Method)
            .Select(g => new PaymentMethodSummaryDto(g.Key.ToString(), g.Sum(p => p.Amount), g.Count()))
            .OrderByDescending(p => p.TotalAmount)
            .ToList();
    }
}

public class GetCashFlowReportQueryHandler(
    IGenericRepository<ReceiptOrder> receiptRepo,
    IGenericRepository<PaymentOrder> paymentRepo,
    IGenericRepository<Expense> expenseRepo)
    : IRequestHandler<GetCashFlowReportQuery, CashFlowDto>
{
    public async Task<CashFlowDto> Handle(GetCashFlowReportQuery request, CancellationToken ct)
    {
        var receipts = await receiptRepo.FindAsync(r =>
            r.CreatedAt >= request.FromDate && r.CreatedAt <= request.ToDate, ct);
        var payments = await paymentRepo.FindAsync(p =>
            p.CreatedAt >= request.FromDate && p.CreatedAt <= request.ToDate, ct);
        var expenses = await expenseRepo.FindAsync(e =>
            e.ExpenseDate >= request.FromDate && e.ExpenseDate <= request.ToDate, ct);

        var totalReceipts = receipts.Sum(r => r.Amount);
        var totalPayments = payments.Sum(p => p.Amount);
        var totalExpenses = expenses.Sum(e => e.Amount);
        var net = totalReceipts - totalPayments - totalExpenses;

        return new CashFlowDto(totalReceipts, totalPayments, totalExpenses, net, receipts.Count, payments.Count);
    }
}

public class GetProfitabilityReportQueryHandler(
    IGenericRepository<Order> orderRepo,
    IGenericRepository<Product> productRepo,
    IGenericRepository<Expense> expenseRepo)
    : IRequestHandler<GetProfitabilityReportQuery, ProfitabilityDto>
{
    public async Task<ProfitabilityDto> Handle(GetProfitabilityReportQuery request, CancellationToken ct)
    {
        var orders = await orderRepo.FindAsync(o =>
            o.WarehouseId == request.WarehouseId &&
            o.CreatedAt >= request.FromDate && o.CreatedAt <= request.ToDate &&
            o.Status == OrderStatus.Closed, ct);

        var products = await productRepo.GetAllAsync(ct);
        var costLookup = products.ToDictionary(p => p.Id, p => p.CostPrice);

        var revenue = orders.Sum(o => o.TotalAmount);
        var cogs = orders.SelectMany(o => o.Lines)
            .Sum(l => l.Quantity * costLookup.GetValueOrDefault(l.ProductId));
        var grossProfit = revenue - cogs;

        var expenses = await expenseRepo.FindAsync(e =>
            e.ExpenseDate >= request.FromDate && e.ExpenseDate <= request.ToDate, ct);
        var opex = expenses.Sum(e => e.Amount);

        var netProfit = grossProfit - opex;
        var margin = revenue > 0 ? netProfit / revenue : 0;

        return new ProfitabilityDto(revenue, cogs, grossProfit, opex, netProfit, margin);
    }
}
