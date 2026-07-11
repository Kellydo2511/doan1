using BookingOderApi.Application.Constants;
using AutoMapper;
using BookingOderApi.Application.Common;
using BookingOderApi.Application.DTOs.Common;
using BookingOderApi.Application.DTOs.Orders;
using BookingOderApi.Application.Exceptions;
using BookingOderApi.Application.Helpers;
using BookingOderApi.Application.Interfaces;
using BookingOderApi.Domain.Entities;
using BookingOderApi.Domain.Enums;

namespace BookingOderApi.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public OrderService(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        IMapper mapper)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<OrderDto> CreateAsync(int userId, CreateOrderRequestDto request, CancellationToken cancellationToken = default)
    {
        return await CreateInternalAsync(userId, request.TableNumber, request.Notes, request.Items, cancellationToken);
    }

    public async Task<OrderDto> CreateCustomerOrderAsync(CreateCustomerOrderRequestDto request, CancellationToken cancellationToken = default)
    {
        return await CreateInternalAsync(
            null,
            request.TableNumber,
            request.Notes,
            request.Items,
            cancellationToken);
    }

    public async Task<OrderDto> GetByOrderCodeAsync(string orderCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(orderCode))
        {
            throw new ApiException("Order code is required.", 400);
        }

        var order = await _orderRepository.GetByOrderCodeAsync(orderCode, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException("Order not found.");
        }

        return _mapper.Map<OrderDto>(order);
    }

    private async Task<OrderDto> CreateInternalAsync(
        int? userId,
        int? tableNumber,
        string? notes,
        IReadOnlyList<CreateOrderItemRequestDto> items,
        CancellationToken cancellationToken)
    {
        var groupedItems = items
            .GroupBy(x => x.ProductId)
            .Select(g => new { ProductId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        var productIds = groupedItems.Select(x => x.ProductId).ToList();
        var products = await _productRepository.GetByIdsAsync(productIds, cancellationToken);
        var productMap = products.ToDictionary(x => x.Id);

        var details = new List<OrderDetail>();
        var stockDeductions = new Dictionary<int, int>();

        foreach (var item in groupedItems)
        {
            if (!productMap.TryGetValue(item.ProductId, out var product))
            {
                throw new NotFoundException($"Product with id {item.ProductId} not found.");
            }

            if (!product.IsActive)
            {
                throw new ApiException($"Product '{product.Name}' is not available.", 400);
            }

            if (!product.Category.IsActive)
            {
                throw new ApiException($"Product '{product.Name}' is not available because its category is inactive.", 400);
            }

            if (product.Quantity < item.Quantity)
            {
                throw new ApiException(
                    $"Insufficient stock for product '{product.Name}'. Available: {product.Quantity}, requested: {item.Quantity}.",
                    400);
            }

            var unitPrice = product.Price;
            var subTotal = unitPrice * item.Quantity;

            details.Add(new OrderDetail
            {
                ProductId = product.Id,
                Quantity = item.Quantity,
                UnitPrice = unitPrice,
                SubTotal = subTotal,
                CreatedAt = DateTime.UtcNow
            });

            stockDeductions[product.Id] = item.Quantity;
        }

        var order = new Order
        {
            OrderCode = OrderCodeGenerator.Generate(),
            TableNumber = tableNumber,
            UserId = userId,
            TotalAmount = details.Sum(x => x.SubTotal),
            Status = OrderStatus.Pending,
            Notes = notes?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        var createdOrder = await _orderRepository.CreateWithDetailsAsync(
            order,
            details,
            stockDeductions,
            cancellationToken);

        var result = await _orderRepository.GetByIdAsync(createdOrder.Id, cancellationToken);

        return _mapper.Map<OrderDto>(result!);
    }

    public async Task<OrderDto> GetByIdAsync(int id, int userId, string role, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(id, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException("Order not found.");
        }

        EnsureCanAccessOrder(order, userId, role);

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<PagedResultDto<OrderDto>> GetAllAsync(
        OrderQueryDto query,
        int userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        OrderStatus? status = null;

        if (!string.IsNullOrWhiteSpace(query.Status))
        {
            status = Enum.Parse<OrderStatus>(query.Status, true);
        }

        int? filterUserId = null;

        var (items, totalCount) = await _orderRepository.GetPagedAsync(
            query.Search,
            status,
            filterUserId,
            query.Page,
            query.PageSize,
            cancellationToken);

        var totalPages = totalCount == 0
            ? 0
            : (int)Math.Ceiling(totalCount / (double)query.PageSize);

        return new PagedResultDto<OrderDto>
        {
            Items = _mapper.Map<IReadOnlyList<OrderDto>>(items),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<OrderDto?> GetPendingByTableAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        if (tableNumber <= 0)
        {
            throw new ApiException("Table number must be greater than 0.", 400);
        }

        var order = await _orderRepository.GetPendingByTableAsync(tableNumber, cancellationToken);

        return order is null ? null : _mapper.Map<OrderDto>(order);
    }

    private static void EnsureCanAccessOrder(Order order, int userId, string role)
    {
        if (role.Equals(AppRoles.Admin, StringComparison.OrdinalIgnoreCase)
            || role.Equals(AppRoles.Staff, StringComparison.OrdinalIgnoreCase)
            || role.Equals(AppRoles.Manager, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        if (order.UserId != userId)
        {
            throw new ForbiddenException("You do not have permission to access this order.");
        }
    }
}
