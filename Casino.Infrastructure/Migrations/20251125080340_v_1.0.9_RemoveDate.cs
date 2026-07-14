using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Casino.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v_109_RemoveDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Date",
                table: "Token");

            migrationBuilder.DropColumn(
                name: "PlayedAt",
                table: "GameHistory");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Date",
                table: "Token",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "PlayedAt",
                table: "GameHistory",
                type: "longtext",
                nullable: false)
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
    }
}
