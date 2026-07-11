using BookingOderApi.API.Extensions;
using BookingOderApi.Application.Constants;
using BookingOderApi.Application.Common;
using BookingOderApi.Application.DTOs.Common;
using BookingOderApi.Application.DTOs.Orders;
using BookingOderApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingOderApi.API.Controllers;

/// <summary>
/// Order management endpoints.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{AppRoles.Admin},{AppRoles.Staff},{AppRoles.Manager}")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    /// <summary>
    /// Creates a new order with multiple products and deducts stock.
    /// </summary>
    /// <param name="request">Order information and items.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created order.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OrderDto>>> Create(
        [FromBody] CreateOrderRequestDto request,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var result = await _orderService.CreateAsync(userId, request, cancellationToken);
        return Ok(ApiResponse<OrderDto>.Ok(result, "Order created successfully."));
    }

    /// <summary>
    /// Gets a paginated list of orders. Admin sees all; staff sees own orders only.
    /// </summary>
    /// <param name="query">Search, status filter and pagination.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Paginated order list.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<PagedResultDto<OrderDto>>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<PagedResultDto<OrderDto>>>> GetAll(
        [FromQuery] OrderQueryDto query,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var role = User.GetRole();
        var result = await _orderService.GetAllAsync(query, userId, role, cancellationToken);
        return Ok(ApiResponse<PagedResultDto<OrderDto>>.Ok(result));
    }

    /// <summary>
    /// Gets the latest pending order for a table (e.g. customer QR order awaiting payment).
    /// </summary>
    /// <param name="tableNumber">Table number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Pending order if found.</returns>
    [HttpGet("pending/table/{tableNumber:int}")]
    [ProducesResponseType(typeof(ApiResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ApiResponse<OrderDto?>>> GetPendingByTable(
        int tableNumber,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.GetPendingByTableAsync(tableNumber, cancellationToken);
        return Ok(ApiResponse<OrderDto?>.Ok(result));
    }

    /// <summary>
    /// Gets order details by id.
    /// </summary>
    /// <param name="id">Order id.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Order details.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var userId = User.GetUserId();
        var role = User.GetRole();
        var result = await _orderService.GetByIdAsync(id, userId, role, cancellationToken);
        return Ok(ApiResponse<OrderDto>.Ok(result));
    }
}
