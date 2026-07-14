using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Casino.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v102_Seeding2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Date",
                table: "Token",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<string>(
                name: "PlayedAt",
                table: "GameHistory",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 1,
                column: "PlayedAt",
                value: "1.6.2025");

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 2,
                column: "PlayedAt",
                value: "20.8.2025");

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 3,
                column: "PlayedAt",
                value: "16.4.2025");

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 1,
                column: "Date",
                value: "16.8.2025");

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 2,
                column: "Date",
                value: "27.7.2025");

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 3,
                column: "Date",
                value: "20.2.2025");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateTime>(
                name: "Date",
                table: "Token",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PlayedAt",
                table: "GameHistory",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 1,
                column: "PlayedAt",
                value: new DateTime(2025, 10, 30, 11, 33, 54, 777, DateTimeKind.Local).AddTicks(697));

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 2,
                column: "PlayedAt",
                value: new DateTime(2025, 10, 30, 11, 33, 54, 779, DateTimeKind.Local).AddTicks(8308));

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 3,
                column: "PlayedAt",
                value: new DateTime(2025, 10, 30, 11, 33, 54, 779, DateTimeKind.Local).AddTicks(8333));

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 1,
                column: "Date",
                value: new DateTime(2025, 10, 30, 11, 33, 54, 780, DateTimeKind.Local).AddTicks(4092));

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 2,
                column: "Date",
                value: new DateTime(2025, 10, 30, 11, 33, 54, 780, DateTimeKind.Local).AddTicks(4275));

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 3,
                column: "Date",
                value: new DateTime(2025, 10, 30, 11, 33, 54, 780, DateTimeKind.Local).AddTicks(4283));
        }
    }
}
