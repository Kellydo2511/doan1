using BookingOderApi.Application.Common;
using BookingOderApi.Application.DTOs.Orders;
using BookingOderApi.Application.DTOs.Products;
using BookingOderApi.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingOderApi.API.Controllers;

/// <summary>
/// Public customer endpoints for QR menu ordering and order tracking.
/// </summary>
[ApiController]
[Route("api/customer")]
[AllowAnonymous]
public class CustomerController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomerController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    /// <summary>
    /// Gets the public menu (active products with available stock).
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Available products.</returns>
    [HttpGet("menu")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<ProductDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ProductDto>>>> GetMenu(
        CancellationToken cancellationToken)
    {
        var result = await _customerService.GetMenuAsync(cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<ProductDto>>.Ok(result));
    }

    /// <summary>
    /// Places a customer order from QR menu (no login required).
    /// </summary>
    /// <param name="request">Table number and order items.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created order.</returns>
    [HttpPost("orders")]
    [ProducesResponseType(typeof(ApiResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OrderDto>>> PlaceOrder(
        [FromBody] CreateCustomerOrderRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _customerService.PlaceOrderAsync(request, cancellationToken);
        return Ok(ApiResponse<OrderDto>.Ok(result, "Order placed successfully."));
    }

    /// <summary>
    /// Tracks an order by its order code.
    /// </summary>
    /// <param name="orderCode">Order code (e.g. ORD20260704150001).</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Order details and status.</returns>
    [HttpGet("orders/{orderCode}")]
    [ProducesResponseType(typeof(ApiResponse<OrderDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<OrderDto>>> TrackOrder(
        string orderCode,
        CancellationToken cancellationToken)
    {
        var result = await _customerService.TrackOrderAsync(orderCode, cancellationToken);
        return Ok(ApiResponse<OrderDto>.Ok(result));
    }
}
