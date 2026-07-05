namespace BookingOderApi.Application.DTOs.Dashboard;

public class RevenueByMonthDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public string MonthLabel { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
}
