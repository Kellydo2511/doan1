using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookingOderApi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ExpandProductImageColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Image",
                table: "Products",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(500)",
                oldMaxLength: 500,
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$VwMM.EsmBBV.Yfn2w18qXexJPMP1xnaZ2MvA33jWjM2TQM9PtwiS6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$VwMM.EsmBBV.Yfn2w18qXexJPMP1xnaZ2MvA33jWjM2TQM9PtwiS6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$VwMM.EsmBBV.Yfn2w18qXexJPMP1xnaZ2MvA33jWjM2TQM9PtwiS6");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "PasswordHash",
                value: "$2a$11$VwMM.EsmBBV.Yfn2w18qXexJPMP1xnaZ2MvA33jWjM2TQM9PtwiS6");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Image",
                table: "Products",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "$2a$11$D.3ZjeJwLFozQyfpbLdKHuO87UCZPRRqk86vOx0vckGTr3SpMYTO.");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "$2a$11$D.3ZjeJwLFozQyfpbLdKHuO87UCZPRRqk86vOx0vckGTr3SpMYTO.");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "$2a$11$D.3ZjeJwLFozQyfpbLdKHuO87UCZPRRqk86vOx0vckGTr3SpMYTO.");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "PasswordHash",
                value: "$2a$11$D.3ZjeJwLFozQyfpbLdKHuO87UCZPRRqk86vOx0vckGTr3SpMYTO.");
        }
    }
}
