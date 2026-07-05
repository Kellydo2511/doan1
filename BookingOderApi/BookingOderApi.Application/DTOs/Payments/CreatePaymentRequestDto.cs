namespace BookingOderApi.Application.DTOs.Payments;

public class CreatePaymentRequestDto
{
    public int OrderId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
}
