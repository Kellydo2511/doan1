using BookingOderApi.Domain.Entities;
using BookingOderApi.Domain.Enums;

namespace BookingOderApi.Infrastructure.Data.Seed;

internal static class DbSeedOrderData
{
    private sealed record OrderTemplate(
        int Id,
        string OrderCode,
        int? TableNumber,
        int UserId,
        OrderStatus Status,
        DateTime CreatedAt,
        string? Notes,
        PaymentMethod? PaymentMethod,
        params (int ProductId, int Quantity)[] Items);

    private static readonly DateTime Today = new(2026, 7, 4, 0, 0, 0, DateTimeKind.Utc);

    private static readonly Dictionary<int, decimal> ProductPrices = new()
    {
        [1] = 30000,
        [2] = 25000,
        [3] = 35000,
        [4] = 32000,
        [5] = 28000,
        [6] = 40000,
        [7] = 40000,
        [8] = 35000,
        [9] = 45000,
        [10] = 55000,
        [11] = 50000,
        [12] = 48000,
        [13] = 52000,
        [14] = 35000,
        [15] = 30000,
        [16] = 28000,
        [17] = 32000,
        [18] = 25000,
        [19] = 20000,
        [20] = 45000,
        [21] = 38000,
        [22] = 42000,
        [23] = 38000,
        [24] = 48000,
        [25] = 55000,
        [26] = 58000,
        [27] = 30000,
        [28] = 32000,
        [29] = 35000,
        [30] = 50000
    };

    private static readonly OrderTemplate[] Templates =
    [
        new(1, "ORD20250805120001", 1, 2, OrderStatus.Paid, new DateTime(2025, 8, 5, 12, 0, 0, DateTimeKind.Utc), null, PaymentMethod.Cash, (1, 2), (6, 1)),
        new(2, "ORD20250820103001", 2, 2, OrderStatus.Paid, new DateTime(2025, 8, 20, 10, 30, 0, DateTimeKind.Utc), null, PaymentMethod.BankTransfer, (3, 2), (18, 1)),
        new(3, "ORD20250910140001", 3, 3, OrderStatus.Paid, new DateTime(2025, 9, 10, 14, 0, 0, DateTimeKind.Utc), null, PaymentMethod.Cash, (1, 3), (9, 1)),
        new(4, "ORD20250925160001", 4, 3, OrderStatus.Paid, new DateTime(2025, 9, 25, 16, 0, 0, DateTimeKind.Utc), null, PaymentMethod.Cash, (6, 2), (7, 1)),
        new(5, "ORD20251012110001", 5, 4, OrderStatus.Paid, new DateTime(2025, 10, 12, 11, 0, 0, DateTimeKind.Utc), null, PaymentMethod.BankTransfer, (10, 1), (11, 1)),
        new(6, "ORD20251028170001", 1, 2, OrderStatus.Paid, new DateTime(2025, 10, 28, 17, 0, 0, DateTimeKind.Utc), "Ít đường", PaymentMethod.Cash, (1, 4), (2, 2)),
        new(7, "ORD20251115120001", 2, 3, OrderStatus.Paid, new DateTime(2025, 11, 15, 12, 0, 0, DateTimeKind.Utc), null, PaymentMethod.Cash, (9, 2), (22, 1)),
        new(8, "ORD20251130100001", 3, 4, OrderStatus.Paid, new DateTime(2025, 11, 30, 10, 0, 0, DateTimeKind.Utc), null, PaymentMethod.BankTransfer, (3, 3), (25, 1)),
        new(9, "ORD20251220140001", 4, 2, OrderStatus.Paid, new DateTime(2025, 12, 20, 14, 0, 0, DateTimeKind.Utc), null, PaymentMethod.Cash, (6, 3), (14, 2)),
        new(10, "ORD20260108150001", 5, 3, OrderStatus.Paid, new DateTime(2026, 1, 8, 15, 0, 0, DateTimeKind.Utc), null, PaymentMethod.Cash, (1, 2), (3, 1), (19, 2)),
        new(11, "ORD20260214120001", 1, 4, OrderStatus.Paid, new DateTime(2026, 2, 14, 12, 0, 0, DateTimeKind.Utc), "Valentine combo", PaymentMethod.BankTransfer, (9, 1), (20, 1), (30, 2)),
        new(12, "ORD20260615160001", 2, 2, OrderStatus.Paid, new DateTime(2026, 6, 15, 16, 0, 0, DateTimeKind.Utc), null, PaymentMethod.Cash, (22, 2), (23, 1)),
        new(13, "ORD20260704090001", 1, 2, OrderStatus.Paid, Today.AddHours(9), null, PaymentMethod.Cash, (1, 2), (6, 1)),
        new(14, "ORD20260704120001", 2, 3, OrderStatus.Paid, Today.AddHours(12), null, PaymentMethod.BankTransfer, (3, 2), (25, 1)),
        new(15, "ORD20260704150001", 3, 4, OrderStatus.Paid, Today.AddHours(15), "Mang đi", PaymentMethod.Cash, (9, 1), (10, 1), (28, 1)),
        new(16, "ORD20260704170001", 4, 2, OrderStatus.Pending, Today.AddHours(17), null, null, (1, 1), (2, 1)),
        new(17, "ORD20260704180001", 5, 3, OrderStatus.Pending, Today.AddHours(18), "Chờ khách xác nhận", null, (6, 2)),
        new(18, "ORD20260703190001", 1, 4, OrderStatus.Pending, Today.AddDays(-1).AddHours(19), null, null, (24, 1), (27, 2)),
        new(19, "ORD20260702110001", 2, 2, OrderStatus.Pending, Today.AddDays(-2).AddHours(11), null, null, (5, 2), (21, 1)),
        new(20, "ORD20260628140001", 4, 3, OrderStatus.Cancelled, new DateTime(2026, 6, 28, 14, 0, 0, DateTimeKind.Utc), "Khách hủy - hết món", null, (26, 1), (29, 1))
    ];

    public static (Order[] Orders, OrderDetail[] Details, Payment[] Payments) Build()
    {
        var orders = new List<Order>();
        var details = new List<OrderDetail>();
        var payments = new List<Payment>();

        var detailId = 1;
        var paymentId = 1;

        foreach (var template in Templates)
        {
            decimal totalAmount = 0;

            foreach (var (productId, quantity) in template.Items)
            {
                var unitPrice = ProductPrices[productId];
                var subTotal = unitPrice * quantity;
                totalAmount += subTotal;

                details.Add(new OrderDetail
                {
                    Id = detailId++,
                    OrderId = template.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    UnitPrice = unitPrice,
                    SubTotal = subTotal,
                    CreatedAt = template.CreatedAt
                });
            }

            orders.Add(new Order
            {
                Id = template.Id,
                OrderCode = template.OrderCode,
                TableNumber = template.TableNumber,
                UserId = template.UserId,
                TotalAmount = totalAmount,
                Status = template.Status,
                Notes = template.Notes,
                CreatedAt = template.CreatedAt
            });

            if (template.Status == OrderStatus.Paid && template.PaymentMethod is not null)
            {
                payments.Add(new Payment
                {
                    Id = paymentId++,
                    OrderId = template.Id,
                    Amount = totalAmount,
                    PaymentMethod = template.PaymentMethod.Value,
                    Status = PaymentStatus.Completed,
                    TransactionCode = template.PaymentMethod == PaymentMethod.BankTransfer
                        ? $"TXN{template.OrderCode}"
                        : null,
                    PaidAt = template.CreatedAt.AddMinutes(15),
                    CreatedAt = template.CreatedAt
                });
            }
        }

        return (orders.ToArray(), details.ToArray(), payments.ToArray());
    }
}
