namespace BookingOderApi.Application.DTOs.Orders;

public class OrderDto
{
    public int Id { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public int? TableNumber { get; set; }
    public int? UserId { get; set; }
    public string? UserFullName { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<OrderDetailDto> Items { get; set; } = new();
}
