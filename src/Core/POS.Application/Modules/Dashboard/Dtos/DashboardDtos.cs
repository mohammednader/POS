namespace POS.Application.Modules.Dashboard.Dtos;

public record DashboardSummaryDto(
    decimal TodayRevenue,
    int TodayOrders,
    decimal MonthRevenue,
    int MonthOrders,
    int TotalCustomers,
    int TotalProducts,
    int LowStockCount,
    IReadOnlyList<DailyPointDto> RevenueLast14Days,
    IReadOnlyList<TopProductDto> TopProducts,
    IReadOnlyList<RecentOrderDto> RecentOrders);

public record DailyPointDto(DateTime Date, decimal Revenue, int OrderCount);

public record TopProductDto(string ProductName, decimal QtySold, decimal Revenue);

public record RecentOrderDto(Guid Id, string OrderNumber, decimal Total, string Status, DateTime CreatedAt);
