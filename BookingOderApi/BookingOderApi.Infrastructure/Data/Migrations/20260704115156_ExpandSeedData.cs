using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BookingOderApi.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class ExpandSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FullName", "PasswordHash", "RoleId" },
                values: new object[] { "Nguyễn Văn Staff", "$2a$11$b3Mgc2qroWp1MS3ajMg.cuCLqMyagdsXxtgoKhhyUK2IqJYSpDpGO", 2 });

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Sales staff", "Staff" });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedAt", "Notes", "OrderCode", "Status", "TableNumber", "TotalAmount", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 8, 5, 12, 0, 0, 0, DateTimeKind.Utc), null, "ORD20250805120001", "Paid", 1, 100000m, null, 2 },
                    { 2, new DateTime(2025, 8, 20, 10, 30, 0, 0, DateTimeKind.Utc), null, "ORD20250820103001", "Paid", 2, 95000m, null, 2 },
                    { 6, new DateTime(2025, 10, 28, 17, 0, 0, 0, DateTimeKind.Utc), "Ít đường", "ORD20251028170001", "Paid", 1, 170000m, null, 2 },
                    { 9, new DateTime(2025, 12, 20, 14, 0, 0, 0, DateTimeKind.Utc), null, "ORD20251220140001", "Paid", 4, 190000m, null, 2 },
                    { 12, new DateTime(2026, 6, 15, 16, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260615160001", "Paid", 2, 122000m, null, 2 },
                    { 13, new DateTime(2026, 7, 4, 9, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260704090001", "Paid", 1, 100000m, null, 2 },
                    { 16, new DateTime(2026, 7, 4, 17, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260704170001", "Pending", 4, 55000m, null, 2 },
                    { 19, new DateTime(2026, 7, 2, 11, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260702110001", "Pending", 2, 94000m, null, 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "CreatedAt", "Description", "Image", "IsActive", "Name", "Price", "Quantity", "UpdatedAt" },
                values: new object[,]
                {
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

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$b3Mgc2qroWp1MS3ajMg.cuCLqMyagdsXxtgoKhhyUK2IqJYSpDpGO");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "FullName", "IsActive", "PasswordHash", "RoleId", "UpdatedAt", "Username" },
                values: new object[,]
                {
                    { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Trần Thị Lan", true, "$2a$11$b3Mgc2qroWp1MS3ajMg.cuCLqMyagdsXxtgoKhhyUK2IqJYSpDpGO", 2, null, "staff2" },
                    { 4, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Lê Minh Tuấn", true, "$2a$11$b3Mgc2qroWp1MS3ajMg.cuCLqMyagdsXxtgoKhhyUK2IqJYSpDpGO", 2, null, "staff3" }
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
                    { 11, new DateTime(2025, 10, 28, 17, 0, 0, 0, DateTimeKind.Utc), 6, 1, 4, 120000m, 30000m, null },
                    { 12, new DateTime(2025, 10, 28, 17, 0, 0, 0, DateTimeKind.Utc), 6, 2, 2, 50000m, 25000m, null },
                    { 17, new DateTime(2025, 12, 20, 14, 0, 0, 0, DateTimeKind.Utc), 9, 6, 3, 120000m, 40000m, null },
                    { 18, new DateTime(2025, 12, 20, 14, 0, 0, 0, DateTimeKind.Utc), 9, 14, 2, 70000m, 35000m, null },
                    { 25, new DateTime(2026, 6, 15, 16, 0, 0, 0, DateTimeKind.Utc), 12, 22, 2, 84000m, 42000m, null },
                    { 26, new DateTime(2026, 6, 15, 16, 0, 0, 0, DateTimeKind.Utc), 12, 23, 1, 38000m, 38000m, null },
                    { 27, new DateTime(2026, 7, 4, 9, 0, 0, 0, DateTimeKind.Utc), 13, 1, 2, 60000m, 30000m, null },
                    { 28, new DateTime(2026, 7, 4, 9, 0, 0, 0, DateTimeKind.Utc), 13, 6, 1, 40000m, 40000m, null },
                    { 34, new DateTime(2026, 7, 4, 17, 0, 0, 0, DateTimeKind.Utc), 16, 1, 1, 30000m, 30000m, null },
                    { 35, new DateTime(2026, 7, 4, 17, 0, 0, 0, DateTimeKind.Utc), 16, 2, 1, 25000m, 25000m, null },
                    { 39, new DateTime(2026, 7, 2, 11, 0, 0, 0, DateTimeKind.Utc), 19, 5, 2, 56000m, 28000m, null },
                    { 40, new DateTime(2026, 7, 2, 11, 0, 0, 0, DateTimeKind.Utc), 19, 21, 1, 38000m, 38000m, null }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "CreatedAt", "Notes", "OrderCode", "Status", "TableNumber", "TotalAmount", "UpdatedAt", "UserId" },
                values: new object[,]
                {
                    { 3, new DateTime(2025, 9, 10, 14, 0, 0, 0, DateTimeKind.Utc), null, "ORD20250910140001", "Paid", 3, 135000m, null, 3 },
                    { 4, new DateTime(2025, 9, 25, 16, 0, 0, 0, DateTimeKind.Utc), null, "ORD20250925160001", "Paid", 4, 120000m, null, 3 },
                    { 5, new DateTime(2025, 10, 12, 11, 0, 0, 0, DateTimeKind.Utc), null, "ORD20251012110001", "Paid", 5, 105000m, null, 4 },
                    { 7, new DateTime(2025, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), null, "ORD20251115120001", "Paid", 2, 132000m, null, 3 },
                    { 8, new DateTime(2025, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), null, "ORD20251130100001", "Paid", 3, 160000m, null, 4 },
                    { 10, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260108150001", "Paid", 5, 135000m, null, 3 },
                    { 11, new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), "Valentine combo", "ORD20260214120001", "Paid", 1, 190000m, null, 4 },
                    { 14, new DateTime(2026, 7, 4, 12, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260704120001", "Paid", 2, 125000m, null, 3 },
                    { 15, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), "Mang đi", "ORD20260704150001", "Paid", 3, 132000m, null, 4 },
                    { 17, new DateTime(2026, 7, 4, 18, 0, 0, 0, DateTimeKind.Utc), "Chờ khách xác nhận", "ORD20260704180001", "Pending", 5, 80000m, null, 3 },
                    { 18, new DateTime(2026, 7, 3, 19, 0, 0, 0, DateTimeKind.Utc), null, "ORD20260703190001", "Pending", 1, 108000m, null, 4 },
                    { 20, new DateTime(2026, 6, 28, 14, 0, 0, 0, DateTimeKind.Utc), "Khách hủy - hết món", "ORD20260628140001", "Cancelled", 4, 93000m, null, 3 }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "CreatedAt", "OrderId", "PaidAt", "PaymentMethod", "Status", "TransactionCode", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 100000m, new DateTime(2025, 8, 5, 12, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2025, 8, 5, 12, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 2, 95000m, new DateTime(2025, 8, 20, 10, 30, 0, 0, DateTimeKind.Utc), 2, new DateTime(2025, 8, 20, 10, 45, 0, 0, DateTimeKind.Utc), "BankTransfer", "Completed", "TXNORD20250820103001", null },
                    { 6, 170000m, new DateTime(2025, 10, 28, 17, 0, 0, 0, DateTimeKind.Utc), 6, new DateTime(2025, 10, 28, 17, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 9, 190000m, new DateTime(2025, 12, 20, 14, 0, 0, 0, DateTimeKind.Utc), 9, new DateTime(2025, 12, 20, 14, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 12, 122000m, new DateTime(2026, 6, 15, 16, 0, 0, 0, DateTimeKind.Utc), 12, new DateTime(2026, 6, 15, 16, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 13, 100000m, new DateTime(2026, 7, 4, 9, 0, 0, 0, DateTimeKind.Utc), 13, new DateTime(2026, 7, 4, 9, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "Id", "CreatedAt", "OrderId", "ProductId", "Quantity", "SubTotal", "UnitPrice", "UpdatedAt" },
                values: new object[,]
                {
                    { 5, new DateTime(2025, 9, 10, 14, 0, 0, 0, DateTimeKind.Utc), 3, 1, 3, 90000m, 30000m, null },
                    { 6, new DateTime(2025, 9, 10, 14, 0, 0, 0, DateTimeKind.Utc), 3, 9, 1, 45000m, 45000m, null },
                    { 7, new DateTime(2025, 9, 25, 16, 0, 0, 0, DateTimeKind.Utc), 4, 6, 2, 80000m, 40000m, null },
                    { 8, new DateTime(2025, 9, 25, 16, 0, 0, 0, DateTimeKind.Utc), 4, 7, 1, 40000m, 40000m, null },
                    { 9, new DateTime(2025, 10, 12, 11, 0, 0, 0, DateTimeKind.Utc), 5, 10, 1, 55000m, 55000m, null },
                    { 10, new DateTime(2025, 10, 12, 11, 0, 0, 0, DateTimeKind.Utc), 5, 11, 1, 50000m, 50000m, null },
                    { 13, new DateTime(2025, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), 7, 9, 2, 90000m, 45000m, null },
                    { 14, new DateTime(2025, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), 7, 22, 1, 42000m, 42000m, null },
                    { 15, new DateTime(2025, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), 8, 3, 3, 105000m, 35000m, null },
                    { 16, new DateTime(2025, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), 8, 25, 1, 55000m, 55000m, null },
                    { 19, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Utc), 10, 1, 2, 60000m, 30000m, null },
                    { 20, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Utc), 10, 3, 1, 35000m, 35000m, null },
                    { 21, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Utc), 10, 19, 2, 40000m, 20000m, null },
                    { 22, new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), 11, 9, 1, 45000m, 45000m, null },
                    { 23, new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), 11, 20, 1, 45000m, 45000m, null },
                    { 24, new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), 11, 30, 2, 100000m, 50000m, null },
                    { 29, new DateTime(2026, 7, 4, 12, 0, 0, 0, DateTimeKind.Utc), 14, 3, 2, 70000m, 35000m, null },
                    { 30, new DateTime(2026, 7, 4, 12, 0, 0, 0, DateTimeKind.Utc), 14, 25, 1, 55000m, 55000m, null },
                    { 31, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), 15, 9, 1, 45000m, 45000m, null },
                    { 32, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), 15, 10, 1, 55000m, 55000m, null },
                    { 33, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), 15, 28, 1, 32000m, 32000m, null },
                    { 36, new DateTime(2026, 7, 4, 18, 0, 0, 0, DateTimeKind.Utc), 17, 6, 2, 80000m, 40000m, null },
                    { 37, new DateTime(2026, 7, 3, 19, 0, 0, 0, DateTimeKind.Utc), 18, 24, 1, 48000m, 48000m, null },
                    { 38, new DateTime(2026, 7, 3, 19, 0, 0, 0, DateTimeKind.Utc), 18, 27, 2, 60000m, 30000m, null },
                    { 41, new DateTime(2026, 6, 28, 14, 0, 0, 0, DateTimeKind.Utc), 20, 26, 1, 58000m, 58000m, null },
                    { 42, new DateTime(2026, 6, 28, 14, 0, 0, 0, DateTimeKind.Utc), 20, 29, 1, 35000m, 35000m, null }
                });

            migrationBuilder.InsertData(
                table: "Payments",
                columns: new[] { "Id", "Amount", "CreatedAt", "OrderId", "PaidAt", "PaymentMethod", "Status", "TransactionCode", "UpdatedAt" },
                values: new object[,]
                {
                    { 3, 135000m, new DateTime(2025, 9, 10, 14, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2025, 9, 10, 14, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 4, 120000m, new DateTime(2025, 9, 25, 16, 0, 0, 0, DateTimeKind.Utc), 4, new DateTime(2025, 9, 25, 16, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 5, 105000m, new DateTime(2025, 10, 12, 11, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2025, 10, 12, 11, 15, 0, 0, DateTimeKind.Utc), "BankTransfer", "Completed", "TXNORD20251012110001", null },
                    { 7, 132000m, new DateTime(2025, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), 7, new DateTime(2025, 11, 15, 12, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 8, 160000m, new DateTime(2025, 11, 30, 10, 0, 0, 0, DateTimeKind.Utc), 8, new DateTime(2025, 11, 30, 10, 15, 0, 0, DateTimeKind.Utc), "BankTransfer", "Completed", "TXNORD20251130100001", null },
                    { 10, 135000m, new DateTime(2026, 1, 8, 15, 0, 0, 0, DateTimeKind.Utc), 10, new DateTime(2026, 1, 8, 15, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null },
                    { 11, 190000m, new DateTime(2026, 2, 14, 12, 0, 0, 0, DateTimeKind.Utc), 11, new DateTime(2026, 2, 14, 12, 15, 0, 0, DateTimeKind.Utc), "BankTransfer", "Completed", "TXNORD20260214120001", null },
                    { 14, 125000m, new DateTime(2026, 7, 4, 12, 0, 0, 0, DateTimeKind.Utc), 14, new DateTime(2026, 7, 4, 12, 15, 0, 0, DateTimeKind.Utc), "BankTransfer", "Completed", "TXNORD20260704120001", null },
                    { 15, 132000m, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Utc), 15, new DateTime(2026, 7, 4, 15, 15, 0, 0, DateTimeKind.Utc), "Cash", "Completed", null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Payments",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Name" },
                values: new object[] { "Store manager", "Manager" });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[] { 3, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Sales staff", "Staff", null });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$npHQnPcEAtQQIAJVqiaRw.UZYn1RxXtm48JO4OZvnblnZ9nX.mgwi");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "FullName", "PasswordHash", "RoleId" },
                values: new object[] { "Staff User", "$2a$11$npHQnPcEAtQQIAJVqiaRw.UZYn1RxXtm48JO4OZvnblnZ9nX.mgwi", 3 });
        }
    }
}
