using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Casino.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v103_DecimalToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Amount",
                table: "Token",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "WinAmount",
                table: "GameHistory",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "BetAmount",
                table: "GameHistory",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "MinBet",
                table: "Game",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "MaxBet",
                table: "Game",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "PotentialWin",
                table: "Bet",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.AlterColumn<int>(
                name: "Amount",
                table: "Bet",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(65,30)");

            migrationBuilder.UpdateData(
                table: "Bet",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Amount", "PotentialWin" },
                values: new object[] { 20, 40 });

            migrationBuilder.UpdateData(
                table: "Bet",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Amount", "PotentialWin" },
                values: new object[] { 40, 80 });

            migrationBuilder.UpdateData(
                table: "Bet",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Amount", "PotentialWin" },
                values: new object[] { 5, 10 });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MaxBet", "MinBet" },
                values: new object[] { 100, 1 });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "MaxBet", "MinBet" },
                values: new object[] { 100, 1 });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "MaxBet", "MinBet" },
                values: new object[] { 100, 5 });

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BetAmount", "WinAmount" },
                values: new object[] { 50, 100 });

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BetAmount", "WinAmount" },
                values: new object[] { 50, 0 });

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BetAmount", "WinAmount" },
                values: new object[] { 5, 15 });

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 1,
                column: "Amount",
                value: 10);

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 2,
                column: "Amount",
                value: 100);

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 3,
                column: "Amount",
                value: 30);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "Token",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "WinAmount",
                table: "GameHistory",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "BetAmount",
                table: "GameHistory",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "MinBet",
                table: "Game",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "MaxBet",
                table: "Game",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "PotentialWin",
                table: "Bet",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "Bet",
                type: "decimal(65,30)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Bet",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Amount", "PotentialWin" },
                values: new object[] { 20m, 40m });

            migrationBuilder.UpdateData(
                table: "Bet",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Amount", "PotentialWin" },
                values: new object[] { 40m, 80m });

            migrationBuilder.UpdateData(
                table: "Bet",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Amount", "PotentialWin" },
                values: new object[] { 5m, 10m });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "MaxBet", "MinBet" },
                values: new object[] { 100m, 1m });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "MaxBet", "MinBet" },
                values: new object[] { 100m, 1m });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "MaxBet", "MinBet" },
                values: new object[] { 100m, 5m });

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BetAmount", "WinAmount" },
                values: new object[] { 50m, 100m });

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BetAmount", "WinAmount" },
                values: new object[] { 50m, 0m });

            migrationBuilder.UpdateData(
                table: "GameHistory",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BetAmount", "WinAmount" },
                values: new object[] { 5m, 15m });

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 1,
                column: "Amount",
                value: 10m);

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 2,
                column: "Amount",
                value: 100m);

            migrationBuilder.UpdateData(
                table: "Token",
                keyColumn: "Id",
                keyValue: 3,
                column: "Amount",
                value: 30m);
        }
    }
}
