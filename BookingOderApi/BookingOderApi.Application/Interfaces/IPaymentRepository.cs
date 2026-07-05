using BookingOderApi.Application.DTOs.Payments;
using BookingOderApi.Domain.Entities;

namespace BookingOderApi.Application.Interfaces;

public interface IPaymentRepository
{
    Task<Payment?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Payment?> GetByOrderIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<bool> ExistsByOrderIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<Payment> ProcessPaymentAsync(
        int orderId,
        decimal amount,
        Domain.Enums.PaymentMethod paymentMethod,
        CancellationToken cancellationToken = default);
}
