using BookingOderApi.Application.DTOs.Dashboard;
using BookingOderApi.Application.Interfaces;
using BookingOderApi.Domain.Enums;
using BookingOderApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingOderApi.Infrastructure.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private const int RevenueMonths = 12;

    private readonly ApplicationDbContext _context;

    public DashboardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var today = DateTime.UtcNow.Date;
        var tomorrow = today.AddDays(1);
        var rangeStart = new DateTime(today.Year, today.Month, 1).AddMonths(-(RevenueMonths - 1));

        var totalRevenue = await _context.Payments
            .Where(x => x.Status == PaymentStatus.Completed)
            .SumAsync(x => x.Amount, cancellationToken);

        var todayRevenue = await _context.Payments
            .Where(x =>
                x.Status == PaymentStatus.Completed &&
                x.PaidAt >= today &&
                x.PaidAt < tomorrow)
            .SumAsync(x => x.Amount, cancellationToken);

        var totalOrders = await _context.Orders.CountAsync(cancellationToken);
        var pendingOrders = await _context.Orders.CountAsync(x => x.Status == OrderStatus.Pending, cancellationToken);
        var paidOrders = await _context.Orders.CountAsync(x => x.Status == OrderStatus.Paid, cancellationToken);
        var cancelledOrders = await _context.Orders.CountAsync(x => x.Status == OrderStatus.Cancelled, cancellationToken);

        var top5Products = await _context.OrderDetails
            .Where(x => x.Order.Status == OrderStatus.Paid)
            .GroupBy(x => new { x.ProductId, x.Product.Name })
            .Select(g => new TopProductDto
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                TotalQuantitySold = g.Sum(x => x.Quantity),
                TotalRevenue = g.Sum(x => x.SubTotal)
            })
            .OrderByDescending(x => x.TotalQuantitySold)
            .ThenByDescending(x => x.TotalRevenue)
            .Take(5)
            .ToListAsync(cancellationToken);

        var revenueByMonthRaw = await _context.Payments
            .Where(x =>
                x.Status == PaymentStatus.Completed &&
                x.PaidAt >= rangeStart)
            .GroupBy(x => new
            {
                Year = x.PaidAt!.Value.Year,
                Month = x.PaidAt!.Value.Month
            })
            .Select(g => new MonthlyRevenueAggregate
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                Revenue = g.Sum(x => x.Amount)
            })
            .ToListAsync(cancellationToken);

        var revenueByMonth = BuildRevenueByMonth(rangeStart, revenueByMonthRaw);

        return new DashboardDto
        {
            TotalRevenue = totalRevenue,
            TodayRevenue = todayRevenue,
            TotalOrders = totalOrders,
            PendingOrders = pendingOrders,
            PaidOrders = paidOrders,
            CancelledOrders = cancelledOrders,
            Top5Products = top5Products,
            RevenueByMonth = revenueByMonth
        };
    }

    private static List<RevenueByMonthDto> BuildRevenueByMonth(
        DateTime rangeStart,
        IReadOnlyList<MonthlyRevenueAggregate> revenueByMonthRaw)
    {
        var revenueLookup = revenueByMonthRaw.ToDictionary(
            x => (x.Year, x.Month),
            x => x.Revenue);

        var result = new List<RevenueByMonthDto>();

        for (var i = 0; i < RevenueMonths; i++)
        {
            var monthDate = rangeStart.AddMonths(i);
            revenueLookup.TryGetValue((monthDate.Year, monthDate.Month), out var revenue);

            result.Add(new RevenueByMonthDto
            {
                Year = monthDate.Year,
                Month = monthDate.Month,
                MonthLabel = monthDate.ToString("yyyy-MM"),
                Revenue = revenue
            });
        }

        return result;
    }

    private sealed class MonthlyRevenueAggregate
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Revenue { get; set; }
    }
}
