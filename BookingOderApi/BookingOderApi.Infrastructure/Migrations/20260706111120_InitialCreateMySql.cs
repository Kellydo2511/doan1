using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookingOderApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateMySql : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Image = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    FullName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PasswordHash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RoleId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderCode = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TableNumber = table.Column<int>(type: "int", nullable: true),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Notes = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SubTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    TransactionCode = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PaidAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "IsActive", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Cà phê", null },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Trà", null },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Đá xay", null },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Nước ép", null },
                    { 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), true, "Bánh ngọt", null }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System administrator", "Admin", null },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sales staff", "Staff", null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "Image", "IsActive", "Name", "Price", "Quantity", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cà phê sữa truyền thống", "https://images.unsplash.com/photo-1509042239860-f550ce710b93", true, "Cà phê sữa", 30000m, 100, null },
                    { 2, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cà phê đen đậm vị", "", true, "Cà phê đen", 25000m, 100, null },
                    { 3, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cà phê bạc xỉu", "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085", true, "Bạc xỉu", 35000m, 100, null },
                    { 4, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cà phê sữa đá", "", true, "Cà phê sữa đá", 32000m, 100, null },
                    { 5, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Espresso Ý", "", true, "Espresso", 28000m, 100, null },
                    { 6, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trà đào cam sả", "https://images.unsplash.com/photo-1556679343-c7306c1976bc", true, "Trà đào", 40000m, 100, null },
                    { 7, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trà vải tươi", "", true, "Trà vải", 40000m, 100, null },
                    { 8, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trà sen vàng", "", true, "Trà sen", 35000m, 100, null },
                    { 9, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trà sữa trân châu đường đen", "", true, "Trà sữa trân châu", 45000m, 100, null },
                    { 10, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Matcha xanh Nhật Bản", "", true, "Matcha đá xay", 55000m, 100, null },
                    { 11, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cacao đá xay béo ngậy", "", true, "Cacao đá xay", 50000m, 100, null },
                    { 12, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Dưa hấu đá xay mát lạnh", "", true, "Dưa hấu đá xay", 48000m, 100, null },
                    { 13, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Việt quất đá xay chua ngọt", "", true, "Việt quất đá xay", 52000m, 100, null },
                    { 14, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước cam vắt tươi", "", true, "Cam vắt", 35000m, 100, null },
                    { 15, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước ép ổi hồng", "", true, "Nước ép ổi", 30000m, 100, null },
                    { 16, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước ép dưa hấu", "", true, "Nước ép dưa hấu", 28000m, 100, null },
                    { 17, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước ép cóc muối ớt", "", true, "Nước ép cóc", 32000m, 100, null },
                    { 18, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bánh sừng bò Pháp", "", true, "Bánh croissant", 25000m, 50, null },
                    { 19, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bánh mì bơ tỏi", "", true, "Bánh mì bơ", 20000m, 50, null },
                    { 20, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bánh tiramisu Ý", "", true, "Tiramisu", 45000m, 30, null },
                    { 21, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cà phê muối biển đặc trưng", "", true, "Cà phê muối", 38000m, 80, null },
                    { 22, 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Latte sữa nóng", "", true, "Latte", 42000m, 80, null },
                    { 23, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trà tắc mật ong", "", true, "Trà tắc", 38000m, 90, null },
                    { 24, 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trà sữa matcha Nhật", "", true, "Trà sữa matcha", 48000m, 90, null },
                    { 25, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sinh tố bơ sữa đặc", "", true, "Sinh tố bơ", 55000m, 70, null },
                    { 26, 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Oreo đá xay kem tươi", "", true, "Oreo đá xay", 58000m, 70, null },
                    { 27, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước ép cà rốt cam", "", true, "Nước ép cà rốt", 30000m, 80, null },
                    { 28, 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nước ép khế thơm", "", true, "Nước ép thơm", 32000m, 80, null },
                    { 29, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bánh su kem vani", "", true, "Bánh su kem", 35000m, 40, null },
                    { 30, 5, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cheesecake New York", "", true, "Cheesecake", 50000m, 25, null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "FullName", "IsActive", "PasswordHash", "RoleId", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Admin User", true, "$2a$11$D.3ZjeJwLFozQyfpbLdKHuO87UCZPRRqk86vOx0vckGTr3SpMYTO.", 1, null, "admin" },
                    { 2, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Nguyễn Văn Staff", true, "$2a$11$D.3ZjeJwLFozQyfpbLdKHuO87UCZPRRqk86vOx0vckGTr3SpMYTO.", 2, null, "staff" },
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trần Thị Lan", true, "$2a$11$D.3ZjeJwLFozQyfpbLdKHuO87UCZPRRqk86vOx0vckGTr3SpMYTO.", 2, null, "staff2" },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Lê Minh Tuấn", true, "$2a$11$D.3ZjeJwLFozQyfpbLdKHuO87UCZPRRqk86vOx0vckGTr3SpMYTO.", 2, null, "staff3" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedAt", "Notes", "OrderCode", "Status", "TableNumber", "TotalAmount", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 5, 12, 0, 0, 0, DateTimeKind.Utc), null, "ORD20250805120001", "Paid", 1, 100000m, null, 2 },
                    { 2, new DateTime(2025, 8, 20, 10, 30, 0, 0, DateTimeKind.Utc), null, "ORD20250820103001", "Paid", 2, 95000m, null, 2 },
                    { 3, new DateTime(2025, 9, 10, 14, 0, 0, 0, DateTimeKind.Utc), null, "ORD20250910140001", "Paid", 3, 135000m, null, 3 },
                    { 4, new DateTime(2025, 9, 25, 16, 0, 0, 0, DateTimeKind.Utc), null, "ORD20250925160001", "Paid", 4, 120000m, null, 3 },
                    { 5, new DateTime(2025, 10, 12, 11, 0, 0, 0, DateTimeKind.Utc), null, "ORD20251012110001", "Paid", 5, 105000m, null, 4 },
                    { 6, new DateTime(2025, 10, 28, 17, 0, 0, 0, DateTimeKind.Utc), "Ít đường", "ORD20251028170001", "Paid", 1, 170000m, null, 2 },
                    { 7, new DateTime(2025, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), null, "ORD20251115120001", "Paid", 2, 132000m, null, 3 },
                    { 8, new DateTime(2025, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), null, "ORD20251130100001", "Paid", 3, 160000m, null, 4 },
                    { 9, new DateTime(2025, 12, 20, 14, 0, 0, 0, DateTimeKind.Utc), null, "ORD20251220140001", "Paid", 4, 190000m, null, 2 },
                    { 10, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260108150001", "Paid", 5, 135000m, null, 3 },
                    { 11, new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), "Valentine combo", "ORD20260214120001", "Paid", 1, 190000m, null, 4 },
                    { 12, new DateTime(2026, 6, 15, 16, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260615160001", "Paid", 2, 122000m, null, 2 },
                    { 13, new DateTime(2026, 7, 4, 9, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260704090001", "Paid", 1, 100000m, null, 2 },
                    { 14, new DateTime(2026, 7, 4, 12, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260704120001", "Paid", 2, 125000m, null, 3 },
                    { 15, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), "Mang đi", "ORD20260704150001", "Paid", 3, 132000m, null, 4 },
                    { 16, new DateTime(2026, 7, 4, 17, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260704170001", "Pending", 4, 55000m, null, 2 },
                    { 17, new DateTime(2026, 7, 4, 18, 0, 0, 0, DateTimeKind.Utc), "Chờ khách xác nhận", "ORD20260704180001", "Pending", 5, 80000m, null, 3 },
                    { 18, new DateTime(2026, 7, 3, 19, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260703190001", "Pending", 1, 108000m, null, 4 },
                    { 19, new DateTime(2026, 7, 2, 11, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260702110001", "Pending", 2, 94000m, null, 2 },
                    { 20, new DateTime(2026, 6, 28, 14, 0, 0, 0, DateTimeKind.Utc), "Khách hủy - hết món", "ORD20260628140001", "Cancelled", 4, 93000m, null, 3 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "Id", "CreatedAt", "OrderId", "ProductId", "Quantity", "SubTotal", "UnitPrice", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 5, 12, 0, 0, 0, DateTimeKind.Utc), 1, 1, 2, 60000m, 30000m, null },
                    { 2, new DateTime(2025, 8, 5, 12, 0, 0, 0, DateTimeKind.Utc), 1, 6, 1, 40000m, 40000m, null },
                    { 3, new DateTime(2025, 8, 20, 10, 30, 0, 0, DateTimeKind.Utc), 2, 3, 2, 70000m, 35000m, null },
                    { 4, new DateTime(2025, 8, 20, 10, 30, 0, 0, DateTimeKind.Utc), 2, 18, 1, 25000m, 25000m, null },
                    { 5, new DateTime(2025, 9, 10, 14, 0, 0, 0, DateTimeKind.Utc), 3, 1, 3, 90000m, 30000m, null },
                    { 6, new DateTime(2025, 9, 10, 14, 0, 0, 0, DateTimeKind.Utc), 3, 9, 1, 45000m, 45000m, null },
                    { 7, new DateTime(2025, 9, 25, 16, 0, 0, 0, DateTimeKind.Utc), 4, 6, 2, 80000m, 40000m, null },
                    { 8, new DateTime(2025, 9, 25, 16, 0, 0, 0, DateTimeKind.Utc), 4, 7, 1, 40000m, 40000m, null },
                    { 9, new DateTime(2025, 10, 12, 11, 0, 0, 0, DateTimeKind.Utc), 5, 10, 1, 55000m, 55000m, null },
                    { 10, new DateTime(2025, 10, 12, 11, 0, 0, 0, DateTimeKind.Utc), 5, 11, 1, 50000m, 50000m, null },
                    { 11, new DateTime(2025, 10, 28, 17, 0, 0, 0, DateTimeKind.Utc), 6, 1, 4, 120000m, 30000m, null },
                    { 12, new DateTime(2025, 10, 28, 17, 0, 0, 0, DateTimeKind.Utc), 6, 2, 2, 50000m, 25000m, null },
                    { 13, new DateTime(2025, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), 7, 9, 2, 90000m, 45000m, null },
                    { 14, new DateTime(2025, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), 7, 22, 1, 42000m, 42000m, null },
                    { 15, new DateTime(2025, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), 8, 3, 3, 105000m, 35000m, null },
                    { 16, new DateTime(2025, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), 8, 25, 1, 55000m, 55000m, null },
                    { 17, new DateTime(2025, 12, 20, 14, 0, 0, 0, DateTimeKind.Utc), 9, 6, 3, 120000m, 40000m, null },
                    { 18, new DateTime(2025, 12, 20, 14, 0, 0, 0, DateTimeKind.Utc), 9, 14, 2, 70000m, 35000m, null },
                    { 19, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Utc), 10, 1, 2, 60000m, 30000m, null },
                    { 20, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Utc), 10, 3, 1, 35000m, 35000m, null },
                    { 21, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Utc), 10, 19, 2, 40000m, 20000m, null },
                    { 22, new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), 11, 9, 1, 45000m, 45000m, null },
                    { 23, new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), 11, 20, 1, 45000m, 45000m, null },
                    { 24, new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), 11, 30, 2, 100000m, 50000m, null },
                    { 25, new DateTime(2026, 6, 15, 16, 0, 0, 0, DateTimeKind.Utc), 12, 22, 2, 84000m, 42000m, null },
                    { 26, new DateTime(2026, 6, 15, 16, 0, 0, 0, DateTimeKind.Utc), 12, 23, 1, 38000m, 38000m, null },
                    { 27, new DateTime(2026, 7, 4, 9, 0, 0, 0, DateTimeKind.Utc), 13, 1, 2, 60000m, 30000m, null },
                    { 28, new DateTime(2026, 7, 4, 9, 0, 0, 0, DateTimeKind.Utc), 13, 6, 1, 40000m, 40000m, null },
                    { 29, new DateTime(2026, 7, 4, 12, 0, 0, 0, DateTimeKind.Utc), 14, 3, 2, 70000m, 35000m, null },
                    { 30, new DateTime(2026, 7, 4, 12, 0, 0, 0, DateTimeKind.Utc), 14, 25, 1, 55000m, 55000m, null },
                    { 31, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), 15, 9, 1, 45000m, 45000m, null },
                    { 32, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), 15, 10, 1, 55000m, 55000m, null },
                    { 33, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), 15, 28, 1, 32000m, 32000m, null },
                    { 34, new DateTime(2026, 7, 4, 17, 0, 0, 0, DateTimeKind.Utc), 16, 1, 1, 30000m, 30000m, null },
                    { 35, new DateTime(2026, 7, 4, 17, 0, 0, 0, DateTimeKind.Utc), 16, 2, 1, 25000m, 25000m, null },
                    { 36, new DateTime(2026, 7, 4, 18, 0, 0, 0, DateTimeKind.Utc), 17, 6, 2, 80000m, 40000m, null },
                    { 37, new DateTime(2026, 7, 3, 19, 0, 0, 0, DateTimeKind.Utc), 18, 24, 1, 48000m, 48000m, null },
                    { 38, new DateTime(2026, 7, 3, 19, 0, 0, 0, DateTimeKind.Utc), 18, 27, 2, 60000m, 30000m, null },
                    { 39, new DateTime(2026, 7, 2, 11, 0, 0, 0, DateTimeKind.Utc), 19, 5, 2, 56000m, 28000m, null },
                    { 40, new DateTime(2026, 7, 2, 11, 0, 0, 0, DateTimeKind.Utc), 19, 21, 1, 38000m, 38000m, null },
                    { 41, new DateTime(2026, 6, 28, 14, 0, 0, 0, DateTimeKind.Utc), 20, 26, 1, 58000m, 58000m, null },
                    { 42, new DateTime(2026, 6, 28, 14, 0, 0, 0, DateTimeKind.Utc), 20, 29, 1, 35000m, 35000m, null }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "CreatedAt", "OrderId", "PaidAt", "PaymentMethod", "Status", "TransactionCode", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 100000m, new DateTime(2025, 8, 5, 12, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2025, 8, 5, 12, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 2, 95000m, new DateTime(2025, 8, 20, 10, 30, 0, 0, DateTimeKind.Utc), 2, new DateTime(2025, 8, 20, 10, 45, 0, 0, DateTimeKind.Utc), "BankTransfer", "Completed", "TXNORD20250820103001", null },
                    { 3, 135000m, new DateTime(2025, 9, 10, 14, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2025, 9, 10, 14, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 4, 120000m, new DateTime(2025, 9, 25, 16, 0, 0, 0, DateTimeKind.Utc), 4, new DateTime(2025, 9, 25, 16, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 5, 105000m, new DateTime(2025, 10, 12, 11, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2025, 10, 12, 11, 15, 0, 0, DateTimeKind.Utc), "BankTransfer", "Completed", "TXNORD20251012110001", null },
                    { 6, 170000m, new DateTime(2025, 10, 28, 17, 0, 0, 0, DateTimeKind.Utc), 6, new DateTime(2025, 10, 28, 17, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 7, 132000m, new DateTime(2025, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), 7, new DateTime(2025, 11, 15, 12, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 8, 160000m, new DateTime(2025, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), 8, new DateTime(2025, 11, 30, 10, 15, 0, 0, DateTimeKind.Utc), "BankTransfer", "Completed", "TXNORD20251130100001", null },
                    { 9, 190000m, new DateTime(2025, 12, 20, 14, 0, 0, 0, DateTimeKind.Utc), 9, new DateTime(2025, 12, 20, 14, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 10, 135000m, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Utc), 10, new DateTime(2026, 1, 8, 15, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 11, 190000m, new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), 11, new DateTime(2026, 2, 14, 12, 15, 0, 0, DateTimeKind.Utc), "BankTransfer", "Completed", "TXNORD20260214120001", null },
                    { 12, 122000m, new DateTime(2026, 6, 15, 16, 0, 0, 0, DateTimeKind.Utc), 12, new DateTime(2026, 6, 15, 16, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 13, 100000m, new DateTime(2026, 7, 4, 9, 0, 0, 0, DateTimeKind.Utc), 13, new DateTime(2026, 7, 4, 9, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 14, 125000m, new DateTime(2026, 7, 4, 12, 0, 0, 0, DateTimeKind.Utc), 14, new DateTime(2026, 7, 4, 12, 15, 0, 0, DateTimeKind.Utc), "BankTransfer", "Completed", "TXNORD20260704120001", null },
                    { 15, 132000m, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), 15, new DateTime(2026, 7, 4, 15, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId",
                table: "Payments",
                column: "OrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Name",
                table: "Roles",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RoleId",
                table: "Users",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
