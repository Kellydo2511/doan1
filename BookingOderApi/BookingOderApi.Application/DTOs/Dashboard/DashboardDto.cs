namespace BookingOderApi.Application.DTOs.Dashboard;

public class DashboardDto
{
    public decimal TotalRevenue { get; set; }
    public decimal TodayRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int PaidOrders { get; set; }
    public int CancelledOrders { get; set; }
    public IReadOnlyList<TopProductDto> Top5Products { get; set; } = Array.Empty<TopProductDto>();
    public IReadOnlyList<RevenueByMonthDto> RevenueByMonth { get; set; } = Array.Empty<RevenueByMonthDto>();
}
