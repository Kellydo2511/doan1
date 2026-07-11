using BookingOderApi.Application.DTOs.Orders;
using BookingOderApi.Application.Interfaces;

using BookingOderApi.Application.DTOs.Products;

namespace BookingOderApi.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly IProductService _productService;
    private readonly IOrderService _orderService;

    public CustomerService(
        IProductService productService,
        IOrderService orderService)
    {
        _productService = productService;
        _orderService = orderService;
    }

    public async Task<IReadOnlyList<ProductDto>> GetMenuAsync(CancellationToken cancellationToken = default)
    {
        var result = await _productService.GetAllAsync(new ProductQueryDto
        {
            Page = 1,
            PageSize = 100,
            SortBy = "name",
            SortDirection = "asc",
            OnlyAvailable = true
        }, cancellationToken);

        return result.Items.ToList();
    }

    public Task<OrderDto> PlaceOrderAsync(CreateCustomerOrderRequestDto request, CancellationToken cancellationToken = default)
    {
        return _orderService.CreateCustomerOrderAsync(request, cancellationToken);
    }

    public Task<OrderDto> TrackOrderAsync(string orderCode, CancellationToken cancellationToken = default)
    {
        return _orderService.GetByOrderCodeAsync(orderCode, cancellationToken);
    }
}
