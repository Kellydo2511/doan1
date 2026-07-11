using BookingOderApi.Application.DTOs.Common;
using BookingOderApi.Application.DTOs.Orders;

namespace BookingOderApi.Application.Interfaces;

public interface IOrderService
{
    Task<OrderDto> CreateAsync(int userId, CreateOrderRequestDto request, CancellationToken cancellationToken = default);
    Task<OrderDto> CreateCustomerOrderAsync(CreateCustomerOrderRequestDto request, CancellationToken cancellationToken = default);
    Task<OrderDto> GetByIdAsync(int id, int userId, string role, CancellationToken cancellationToken = default);
    Task<OrderDto> GetByOrderCodeAsync(string orderCode, CancellationToken cancellationToken = default);
    Task<PagedResultDto<OrderDto>> GetAllAsync(OrderQueryDto query, int userId, string role, CancellationToken cancellationToken = default);
    Task<OrderDto?> GetPendingByTableAsync(int tableNumber, CancellationToken cancellationToken = default);
}
