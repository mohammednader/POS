using MediatR;
namespace POS.Application.Modules.Reporting.Queries.GetDailyReport;
public record GetDailyReportQuery(DateTime Date, Guid WarehouseId) : IRequest<DailyReportDto>;
public record DailyReportDto(
    DateTime Date, Guid WarehouseId,
    decimal TotalSales, decimal TotalCash, decimal TotalCard, decimal TotalCredit,
    decimal TotalDiscounts, decimal TotalTax, decimal TotalVoids,
    decimal TotalExpenses, decimal OpeningFloat, decimal ClosingCash, decimal CashVariance,
    List<TopProductDto> TopProducts);
public record TopProductDto(string ProductName, decimal QuantitySold, decimal Revenue);
