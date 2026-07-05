namespace BookingOderApi.Application.DTOs.Orders;

public class CreateOrderRequestDto
{
    public int? TableNumber { get; set; }
    public string? Notes { get; set; }
    public List<CreateOrderItemRequestDto> Items { get; set; } = new();
}
