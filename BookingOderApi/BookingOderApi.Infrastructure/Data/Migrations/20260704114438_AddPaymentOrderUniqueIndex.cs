using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingOderApi.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentOrderUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_OrderId",
                table: "Payments");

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
                column: "PasswordHash",
                value: "$2a$11$npHQnPcEAtQQIAJVqiaRw.UZYn1RxXtm48JO4OZvnblnZ9nX.mgwi");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId",
                table: "Payments",
                column: "OrderId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_OrderId",
                table: "Payments");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$181meG8dQPRn286GYQe/eeWUZkFGcSbuZoLesonK/GaHYHwjNlgay");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$181meG8dQPRn286GYQe/eeWUZkFGcSbuZoLesonK/GaHYHwjNlgay");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_OrderId",
                table: "Payments",
                column: "OrderId");
        }
    }
}
