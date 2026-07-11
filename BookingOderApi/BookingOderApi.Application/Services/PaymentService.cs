using AutoMapper;
using BookingOderApi.Application.Common;
using BookingOderApi.Application.Constants;
using BookingOderApi.Application.DTOs.Payments;
using BookingOderApi.Application.Exceptions;
using BookingOderApi.Application.Interfaces;
using BookingOderApi.Domain.Entities;
using BookingOderApi.Domain.Enums;

namespace BookingOderApi.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IPaymentRepository _paymentRepository;
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;

    public PaymentService(
        IPaymentRepository paymentRepository,
        IOrderRepository orderRepository,
        IMapper mapper)
    {
        _paymentRepository = paymentRepository;
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<PaymentDto> PayAsync(
        CreatePaymentRequestDto request,
        int userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);

        if (order is null)
        {
            throw new NotFoundException("Order not found.");
        }

        EnsureCanAccessOrder(order, userId, role);

        if (order.Status != OrderStatus.Pending)
        {
            throw new ApiException("Only pending orders can be paid.", 400);
        }

        if (await _paymentRepository.ExistsByOrderIdAsync(request.OrderId, cancellationToken))
        {
            throw new ConflictException("This order has already been paid.");
        }

        if (!Enum.TryParse<PaymentMethod>(request.PaymentMethod, true, out var paymentMethod))
        {
            throw new ApiException("Payment method must be Cash or BankTransfer.", 400);
        }

        var payment = await _paymentRepository.ProcessPaymentAsync(
            request.OrderId,
            order.TotalAmount,
            paymentMethod,
            cancellationToken);

        var result = await _paymentRepository.GetByIdAsync(payment.Id, cancellationToken);

        return _mapper.Map<PaymentDto>(result!);
    }

    public async Task<PaymentDto> GetByIdAsync(int id, int userId, string role, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByIdAsync(id, cancellationToken);

        if (payment is null)
        {
            throw new NotFoundException("Payment not found.");
        }

        EnsureCanAccessOrder(payment.Order, userId, role);

        return _mapper.Map<PaymentDto>(payment);
    }

    public async Task<PaymentDto> GetByOrderIdAsync(int orderId, int userId, string role, CancellationToken cancellationToken = default)
    {
        var payment = await _paymentRepository.GetByOrderIdAsync(orderId, cancellationToken);

        if (payment is null)
        {
            throw new NotFoundException("Payment not found for this order.");
        }

        EnsureCanAccessOrder(payment.Order, userId, role);

        return _mapper.Map<PaymentDto>(payment);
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
            throw new ForbiddenException("You do not have permission to access this payment.");
        }
    }
}
