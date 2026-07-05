using BookingOderApi.Application.DTOs.Auth;
using BookingOderApi.Application.DTOs.Categories;
using BookingOderApi.Application.DTOs.Common;
using BookingOderApi.Application.DTOs.Dashboard;
using BookingOderApi.Application.DTOs.Orders;
using BookingOderApi.Application.DTOs.Payments;
using BookingOderApi.Application.DTOs.Products;
using BookingOderApi.Application.DTOs.Users;

namespace BookingOderApi.API.Swagger;

internal static class SampleDataProvider
{
    private static readonly DateTime SampleDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static object? GetSample(Type type)
    {
        if (type == typeof(object))
        {
            return null;
        }

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(PagedResultDto<>))
        {
            var item = GetSample(type.GetGenericArguments()[0]);
            return new
            {
                items = item is null ? Array.Empty<object>() : new[] { item },
                page = 1,
                pageSize = 10,
                totalCount = 1,
                totalPages = 1
            };
        }

        return TypeSamples.TryGetValue(type, out var sample) ? sample : null;
    }

    private static readonly Dictionary<Type, object> TypeSamples = new()
    {
        [typeof(AuthResponseDto)] = new AuthResponseDto
        {
            Auth = new AuthTokenDto
            {
                Token = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.example",
                ExpiresAt = SampleDate.AddHours(1)
            },
            User = new UserDto
            {
                Id = 1,
                FullName = "Admin User",
                Username = "admin",
                Role = "Admin",
                IsActive = true,
                CreatedAt = SampleDate
            }
        },
        [typeof(UserDto)] = new UserDto
        {
            Id = 1,
            FullName = "Admin User",
            Username = "admin",
            Role = "Admin",
            IsActive = true,
            CreatedAt = SampleDate
        },
        [typeof(UserManagementDto)] = new UserManagementDto
        {
            Id = 2,
            FullName = "Staff User",
            Username = "staff",
            RoleId = 2,
            Role = "Staff",
            IsActive = true,
            CreatedAt = SampleDate
        },
        [typeof(CategoryDto)] = new CategoryDto
        {
            Id = 1,
            Name = "Cà phê",
            IsActive = true,
            CreatedAt = SampleDate
        },
        [typeof(ProductDto)] = new ProductDto
        {
            Id = 1,
            Name = "Cà phê sữa",
            Price = 30000,
            Description = "Cà phê sữa truyền thống",
            ImageUrl = "https://example.com/coffee.jpg",
            Stock = 100,
            CategoryId = 1,
            CategoryName = "Cà phê",
            IsActive = true,
            CreatedAt = SampleDate
        },
        [typeof(OrderDto)] = new OrderDto
        {
            Id = 1,
            OrderCode = "ORD202601010930120001",
            TableNumber = 1,
            UserId = 2,
            UserFullName = "Staff User",
            TotalAmount = 90000,
            Status = "Pending",
            Notes = "Ít đường",
            CreatedAt = SampleDate,
            Items =
            [
                new OrderDetailDto
                {
                    Id = 1,
                    ProductId = 1,
                    ProductName = "Cà phê sữa",
                    Quantity = 2,
                    UnitPrice = 30000,
                    SubTotal = 60000
                }
            ]
        },
        [typeof(PaymentDto)] = new PaymentDto
        {
            Id = 1,
            OrderId = 1,
            OrderCode = "ORD202601010930120001",
            Amount = 90000,
            PaymentDate = SampleDate,
            Method = "Cash",
            Status = "Completed",
            CreatedAt = SampleDate
        },
        [typeof(DashboardDto)] = new DashboardDto
        {
            TotalRevenue = 5200000,
            TodayRevenue = 300000,
            TotalOrders = 120,
            PendingOrders = 15,
            PaidOrders = 95,
            CancelledOrders = 10,
            Top5Products =
            [
                new TopProductDto
                {
                    ProductId = 1,
                    ProductName = "Cà phê sữa",
                    TotalQuantitySold = 150,
                    TotalRevenue = 4500000
                }
            ],
            RevenueByMonth =
            [
                new RevenueByMonthDto
                {
                    Year = 2026,
                    Month = 1,
                    MonthLabel = "2026-01",
                    Revenue = 1200000
                }
            ]
        }
    };
}
