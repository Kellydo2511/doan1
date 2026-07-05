using BookingOderApi.Application.Common;
using BookingOderApi.Application.Interfaces;
using BookingOderApi.Domain.Entities;
using BookingOderApi.Domain.Enums;
using BookingOderApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingOderApi.Infrastructure.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly ApplicationDbContext _context;

    public PaymentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Payment?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Payments
            .Include(x => x.Order)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Payment?> GetByOrderIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return await _context.Payments
            .Include(x => x.Order)
            .FirstOrDefaultAsync(x => x.OrderId == orderId, cancellationToken);
    }

    public async Task<bool> ExistsByOrderIdAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return await _context.Payments
            .AnyAsync(x => x.OrderId == orderId, cancellationToken);
    }

    public async Task<Payment> ProcessPaymentAsync(
        int orderId,
        decimal amount,
        PaymentMethod paymentMethod,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(x => x.Id == orderId, cancellationToken);

            if (order is null)
            {
                throw new ApiException("Order not found.", 404);
            }

            if (order.Status != OrderStatus.Pending)
            {
                throw new ApiException("Only pending orders can be paid.", 400);
            }

            var paymentExists = await _context.Payments
                .AnyAsync(x => x.OrderId == orderId, cancellationToken);

            if (paymentExists)
            {
                throw new ApiException("This order has already been paid.", 409);
            }

            var paymentDate = DateTime.UtcNow;

            var payment = new Payment
            {
                OrderId = orderId,
                Amount = amount,
                PaymentMethod = paymentMethod,
                Status = PaymentStatus.Completed,
                PaidAt = paymentDate,
                CreatedAt = paymentDate
            };

            order.Status = OrderStatus.Paid;
            order.UpdatedAt = paymentDate;

            await _context.Payments.AddAsync(payment, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return payment;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
