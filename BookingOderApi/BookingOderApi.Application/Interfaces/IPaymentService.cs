using BookingOderApi.Application.DTOs.Payments;

namespace BookingOderApi.Application.Interfaces;

public interface IPaymentService
{
    Task<PaymentDto> PayAsync(CreatePaymentRequestDto request, int userId, string role, CancellationToken cancellationToken = default);
    Task<PaymentDto> GetByIdAsync(int id, int userId, string role, CancellationToken cancellationToken = default);
    Task<PaymentDto> GetByOrderIdAsync(int orderId, int userId, string role, CancellationToken cancellationToken = default);
}
