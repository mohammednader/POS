using MediatR;

namespace POS.Application.Modules.Reporting.Queries.GetAnalytics;

public record GetSalesByCategoryQuery(Guid WarehouseId, DateTime FromDate, DateTime ToDate)
    : IRequest<IReadOnlyList<CategorySalesDto>>;

public record GetSalesByPaymentMethodQuery(Guid WarehouseId, DateTime FromDate, DateTime ToDate)
    : IRequest<IReadOnlyList<PaymentMethodSummaryDto>>;

public record GetCashFlowReportQuery(Guid WarehouseId, DateTime FromDate, DateTime ToDate)
    : IRequest<CashFlowDto>;

public record GetProfitabilityReportQuery(Guid WarehouseId, DateTime FromDate, DateTime ToDate)
    : IRequest<ProfitabilityDto>;

public record CategorySalesDto(Guid CategoryId, string CategoryName, decimal TotalQty, decimal TotalRevenue);
public record PaymentMethodSummaryDto(string Method, decimal TotalAmount, int Count);
public record CashFlowDto(
    decimal TotalReceipts, decimal TotalPayments, decimal TotalExpenses,
    decimal NetCashFlow, int ReceiptOrdersCount, int PaymentOrdersCount);
public record ProfitabilityDto(
    decimal Revenue, decimal COGS, decimal GrossProfit,
    decimal OperatingExpenses, decimal NetProfit, decimal Margin);
