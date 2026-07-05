namespace BookingOderApi.Application.DTOs.Orders;

public class CreateCustomerOrderRequestDto
{
    public int TableNumber { get; set; }
    public string? Notes { get; set; }
    public List<CreateOrderItemRequestDto> Items { get; set; } = new();
}
