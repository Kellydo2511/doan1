using BookingOderApi.Application.Common;
using BookingOderApi.Application.Interfaces;
using BookingOderApi.Domain.Entities;
using BookingOderApi.Domain.Enums;
using BookingOderApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingOderApi.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _context;

    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .Include(x => x.User)
            .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<Order?> GetByOrderCodeAsync(string orderCode, CancellationToken cancellationToken = default)
    {
        var normalizedCode = orderCode.Trim();

        return await _context.Orders
            .Include(x => x.User)
            .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x => x.OrderCode == normalizedCode, cancellationToken);
    }

    public async Task<(IReadOnlyList<Order> Items, int TotalCount)> GetPagedAsync(
        string? search,
        OrderStatus? status,
        int? userId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Orders
            .Include(x => x.User)
            .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim().ToLower();
            query = query.Where(x => x.OrderCode.ToLower().Contains(keyword));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        if (userId.HasValue)
        {
            query = query.Where(x => x.UserId == userId.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Order?> GetPendingByTableAsync(int tableNumber, CancellationToken cancellationToken = default)
    {
        return await _context.Orders
            .Include(x => x.User)
            .Include(x => x.OrderDetails)
                .ThenInclude(x => x.Product)
            .Where(x => x.TableNumber == tableNumber && x.Status == OrderStatus.Pending)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Order> CreateWithDetailsAsync(
        Order order,
        IReadOnlyList<OrderDetail> details,
        IReadOnlyDictionary<int, int> stockDeductions,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            foreach (var (productId, quantity) in stockDeductions)
            {
                var product = await _context.Products
                    .FirstOrDefaultAsync(x => x.Id == productId, cancellationToken);

                if (product is null)
                {
                    throw new ApiException($"Product with id {productId} not found.", 404);
                }

                if (product.Quantity < quantity)
                {
                    throw new ApiException(
                        $"Insufficient stock for product '{product.Name}'. Available: {product.Quantity}, requested: {quantity}.",
                        400);
                }

                product.Quantity -= quantity;
                product.UpdatedAt = DateTime.UtcNow;
            }

            await _context.Orders.AddAsync(order, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            foreach (var detail in details)
            {
                detail.OrderId = order.Id;
            }

            await _context.OrderDetails.AddRangeAsync(details, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return order;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
