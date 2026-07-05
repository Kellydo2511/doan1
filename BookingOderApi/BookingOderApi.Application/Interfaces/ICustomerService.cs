using BookingOderApi.Application.DTOs.Orders;
using BookingOderApi.Application.DTOs.Products;

namespace BookingOderApi.Application.Interfaces;

public interface ICustomerService
{
    Task<IReadOnlyList<ProductDto>> GetMenuAsync(CancellationToken cancellationToken = default);
    Task<OrderDto> PlaceOrderAsync(CreateCustomerOrderRequestDto request, CancellationToken cancellationToken = default);
    Task<OrderDto> TrackOrderAsync(string orderCode, CancellationToken cancellationToken = default);
}
