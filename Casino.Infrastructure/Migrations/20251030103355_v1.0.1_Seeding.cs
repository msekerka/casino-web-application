using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Casino.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v101_Seeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Result",
                table: "GameHistory",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Game",
                columns: new[] { "Id", "MaxBet", "MinBet", "Name" },
                values: new object[,]
                {
                    { 1, 100m, 1m, "Ruleta" },
                    { 2, 100m, 1m, "Kostky" },
                    { 3, 100m, 5m, "Blackjack" }
                });

            migrationBuilder.InsertData(
                table: "Token",
                columns: new[] { "Id", "Amount", "Date", "Type", "UserId" },
                values: new object[,]
                {
                    { 1, 10m, new DateTime(2025, 10, 30, 11, 33, 54, 780, DateTimeKind.Local).AddTicks(4092), "Withdraw", 0 },
                    { 2, 100m, new DateTime(2025, 10, 30, 11, 33, 54, 780, DateTimeKind.Local).AddTicks(4275), "Deposit", 0 },
                    { 3, 30m, new DateTime(2025, 10, 30, 11, 33, 54, 780, DateTimeKind.Local).AddTicks(4283), "Withdraw", 0 }
                });

            migrationBuilder.InsertData(
                table: "Bet",
                columns: new[] { "Id", "Amount", "GameId", "PotentialWin", "Status", "UserId" },
                values: new object[,]
                {
                    { 1, 20m, 1, 40m, "Win", 0 },
                    { 2, 40m, 2, 80m, "Win", 0 },
                    { 3, 5m, 3, 10m, "Lose", 0 }
                });

            migrationBuilder.InsertData(
                table: "GameHistory",
                columns: new[] { "Id", "BetAmount", "GameId", "PlayedAt", "Result", "UserId", "WinAmount" },
                values: new object[,]
                {
                    { 1, 50m, 1, new DateTime(2025, 10, 30, 11, 33, 54, 777, DateTimeKind.Local).AddTicks(697), "Win", 0, 100m },
                    { 2, 50m, 2, new DateTime(2025, 10, 30, 11, 33, 54, 779, DateTimeKind.Local).AddTicks(8308), "Lose", 0, 0m },
                    { 3, 5m, 3, new DateTime(2025, 10, 30, 11, 33, 54, 779, DateTimeKind.Local).AddTicks(8333), "Win", 0, 15m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Bet",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bet",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bet",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "Result",
                table: "GameHistory");
        }
    }
}
