using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Casino.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class v_1011_LogicFixes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CurrentTokens", "Email", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { 0m, "player@player.cz", "PLAYER@PLAYER.CZ", "PLAYER", "player" });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageSrc", "MinBet" },
                values: new object[] { "Legendární hra, kde se vsází na čísla, barvy nebo skupiny čísel. Kolo se roztočí, kulička poskočí… a výhra závisí na tom, kde se zastaví.", "/img/games/ruleta.jpg", 10 });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImageSrc", "MinBet" },
                values: new object[] { "Rychlá a jednoduchá hra založená na hodu dvou kostek. Vsadíš na výsledek a sleduješ, jestli ti štěstí přeje.", "/img/games/kostky.jpg", 10 });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "ImageSrc", "MinBet" },
                values: new object[] { "Karetní klasika, kde cílem je získat hodnotu co nejblíže 21, ale nepřesáhnout ji. Hraješ proti dealerovi a rozhoduje taktika i štěstí", "/img/games/blackjack.jpg", 10 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CurrentTokens", "Email", "NormalizedEmail", "NormalizedUserName", "UserName" },
                values: new object[] { 9999m, "admin2@admin.cz", "ADMIN@ADMIN2.CZ", "ADMIN2", "admin2" });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "ImageSrc", "MinBet" },
                values: new object[] { "Example ruleta", "/img/games/test_casino.jpg", 1 });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "ImageSrc", "MinBet" },
                values: new object[] { "Example kostky", "/img/games/test_casino.jpg", 1 });

            migrationBuilder.UpdateData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "ImageSrc", "MinBet" },
                values: new object[] { "Example blackjack", "/img/games/test_casino.jpg", 5 });
        }
    }
}
