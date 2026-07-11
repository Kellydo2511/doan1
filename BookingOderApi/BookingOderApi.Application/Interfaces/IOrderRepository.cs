using BookingOderApi.Domain.Entities;
using BookingOderApi.Domain.Enums;

namespace BookingOderApi.Application.Interfaces;

public interface IOrderRepository
{
    Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Order?> GetByOrderCodeAsync(string orderCode, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Order> Items, int TotalCount)> GetPagedAsync(
        string? search,
        OrderStatus? status,
        int? userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<Order?> GetPendingByTableAsync(int tableNumber, CancellationToken cancellationToken = default);
    Task<Order> CreateWithDetailsAsync(
        Order order,
        IReadOnlyList<OrderDetail> details,
        IReadOnlyDictionary<int, int> stockDeductions,
        CancellationToken cancellationToken = default);
}
