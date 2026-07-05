namespace BookingOderApi.Application.DTOs.Orders;

public class OrderQueryDto
{
    public string? Search { get; set; }
    public string? Status { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
