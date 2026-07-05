using BookingOderApi.Domain.Entities;
using BookingOderApi.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

namespace BookingOderApi.Infrastructure.Data.Seed;

public static class DbSeed
{
    private static readonly string DefaultPasswordHash = PasswordHasher.Hash("123");
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedRoles(modelBuilder);
        SeedUsers(modelBuilder);
        SeedCategories(modelBuilder);
        SeedProducts(modelBuilder);
        SeedOrders(modelBuilder);
    }

    private static void SeedRoles(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>().HasData(
            new Role
            {
                Id = 1,
                Name = "Admin",
                Description = "System administrator",
                CreatedAt = SeedDate
            },
            new Role
            {
                Id = 2,
                Name = "Staff",
                Description = "Sales staff",
                CreatedAt = SeedDate
            });
    }

    private static void SeedUsers(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                FullName = "Admin User",
                Username = "admin",
                PasswordHash = DefaultPasswordHash,
                RoleId = 1,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new User
            {
                Id = 2,
                FullName = "Nguyễn Văn Staff",
                Username = "staff",
                PasswordHash = DefaultPasswordHash,
                RoleId = 2,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new User
            {
                Id = 3,
                FullName = "Trần Thị Lan",
                Username = "staff2",
                PasswordHash = DefaultPasswordHash,
                RoleId = 2,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new User
            {
                Id = 4,
                FullName = "Lê Minh Tuấn",
                Username = "staff3",
                PasswordHash = DefaultPasswordHash,
                RoleId = 2,
                IsActive = true,
                CreatedAt = SeedDate
            });
    }

    private static void SeedCategories(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Cà phê", IsActive = true, CreatedAt = SeedDate },
            new Category { Id = 2, Name = "Trà", IsActive = true, CreatedAt = SeedDate },
            new Category { Id = 3, Name = "Đá xay", IsActive = true, CreatedAt = SeedDate },
            new Category { Id = 4, Name = "Nước ép", IsActive = true, CreatedAt = SeedDate },
            new Category { Id = 5, Name = "Bánh ngọt", IsActive = true, CreatedAt = SeedDate });
    }

    private static void SeedProducts(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "Cà phê sữa",
                CategoryId = 1,
                Price = 30000,
                Quantity = 100,
                Description = "Cà phê sữa truyền thống",
                Image = "https://images.unsplash.com/photo-1509042239860-f550ce710b93",
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 2,
                Name = "Cà phê đen",
                CategoryId = 1,
                Price = 25000,
                Quantity = 100,
                Description = "Cà phê đen đậm vị",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 3,
                Name = "Bạc xỉu",
                CategoryId = 1,
                Price = 35000,
                Quantity = 100,
                Description = "Cà phê bạc xỉu",
                Image = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085",
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 4,
                Name = "Cà phê sữa đá",
                CategoryId = 1,
                Price = 32000,
                Quantity = 100,
                Description = "Cà phê sữa đá",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 5,
                Name = "Espresso",
                CategoryId = 1,
                Price = 28000,
                Quantity = 100,
                Description = "Espresso Ý",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 6,
                Name = "Trà đào",
                CategoryId = 2,
                Price = 40000,
                Quantity = 100,
                Description = "Trà đào cam sả",
                Image = "https://images.unsplash.com/photo-1556679343-c7306c1976bc",
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 7,
                Name = "Trà vải",
                CategoryId = 2,
                Price = 40000,
                Quantity = 100,
                Description = "Trà vải tươi",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 8,
                Name = "Trà sen",
                CategoryId = 2,
                Price = 35000,
                Quantity = 100,
                Description = "Trà sen vàng",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 9,
                Name = "Trà sữa trân châu",
                CategoryId = 2,
                Price = 45000,
                Quantity = 100,
                Description = "Trà sữa trân châu đường đen",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 10,
                Name = "Matcha đá xay",
                CategoryId = 3,
                Price = 55000,
                Quantity = 100,
                Description = "Matcha xanh Nhật Bản",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 11,
                Name = "Cacao đá xay",
                CategoryId = 3,
                Price = 50000,
                Quantity = 100,
                Description = "Cacao đá xay béo ngậy",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 12,
                Name = "Dưa hấu đá xay",
                CategoryId = 3,
                Price = 48000,
                Quantity = 100,
                Description = "Dưa hấu đá xay mát lạnh",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 13,
                Name = "Việt quất đá xay",
                CategoryId = 3,
                Price = 52000,
                Quantity = 100,
                Description = "Việt quất đá xay chua ngọt",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 14,
                Name = "Cam vắt",
                CategoryId = 4,
                Price = 35000,
                Quantity = 100,
                Description = "Nước cam vắt tươi",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 15,
                Name = "Nước ép ổi",
                CategoryId = 4,
                Price = 30000,
                Quantity = 100,
                Description = "Nước ép ổi hồng",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 16,
                Name = "Nước ép dưa hấu",
                CategoryId = 4,
                Price = 28000,
                Quantity = 100,
                Description = "Nước ép dưa hấu",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 17,
                Name = "Nước ép cóc",
                CategoryId = 4,
                Price = 32000,
                Quantity = 100,
                Description = "Nước ép cóc muối ớt",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 18,
                Name = "Bánh croissant",
                CategoryId = 5,
                Price = 25000,
                Quantity = 50,
                Description = "Bánh sừng bò Pháp",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 19,
                Name = "Bánh mì bơ",
                CategoryId = 5,
                Price = 20000,
                Quantity = 50,
                Description = "Bánh mì bơ tỏi",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 20,
                Name = "Tiramisu",
                CategoryId = 5,
                Price = 45000,
                Quantity = 30,
                Description = "Bánh tiramisu Ý",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 21,
                Name = "Cà phê muối",
                CategoryId = 1,
                Price = 38000,
                Quantity = 80,
                Description = "Cà phê muối biển đặc trưng",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 22,
                Name = "Latte",
                CategoryId = 1,
                Price = 42000,
                Quantity = 80,
                Description = "Latte sữa nóng",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 23,
                Name = "Trà tắc",
                CategoryId = 2,
                Price = 38000,
                Quantity = 90,
                Description = "Trà tắc mật ong",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 24,
                Name = "Trà sữa matcha",
                CategoryId = 2,
                Price = 48000,
                Quantity = 90,
                Description = "Trà sữa matcha Nhật",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 25,
                Name = "Sinh tố bơ",
                CategoryId = 3,
                Price = 55000,
                Quantity = 70,
                Description = "Sinh tố bơ sữa đặc",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 26,
                Name = "Oreo đá xay",
                CategoryId = 3,
                Price = 58000,
                Quantity = 70,
                Description = "Oreo đá xay kem tươi",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 27,
                Name = "Nước ép cà rốt",
                CategoryId = 4,
                Price = 30000,
                Quantity = 80,
                Description = "Nước ép cà rốt cam",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 28,
                Name = "Nước ép thơm",
                CategoryId = 4,
                Price = 32000,
                Quantity = 80,
                Description = "Nước ép khế thơm",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 29,
                Name = "Bánh su kem",
                CategoryId = 5,
                Price = 35000,
                Quantity = 40,
                Description = "Bánh su kem vani",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Product
            {
                Id = 30,
                Name = "Cheesecake",
                CategoryId = 5,
                Price = 50000,
                Quantity = 25,
                Description = "Cheesecake New York",
                Image = string.Empty,
                IsActive = true,
                CreatedAt = SeedDate
            });
    }

    private static void SeedOrders(ModelBuilder modelBuilder)
    {
        var (orders, details, payments) = DbSeedOrderData.Build();

        modelBuilder.Entity<Order>().HasData(orders);
        modelBuilder.Entity<OrderDetail>().HasData(details);
        modelBuilder.Entity<Payment>().HasData(payments);
    }
}
