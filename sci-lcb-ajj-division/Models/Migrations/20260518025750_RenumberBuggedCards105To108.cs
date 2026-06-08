using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Models.Migrations
{
    /// <inheritdoc />
    public partial class RenumberBuggedCards105To108 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7cd057eb-e3bd-47a3-8383-792a3ebd4bda", "AQAAAAIAAYagAAAAEDn7Oq+qfrhn1jVwpNedA49L1PXEW7BSFCh6yi3qj5gzYPz9JU6kFDXTfPTqDv/PBA==", "db357a91-4b93-4274-bf0f-3c80b5b56fe4" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User1Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "313e686c-08b3-44f5-ab5d-315e2836898c", "ddf23435-e3fa-4465-be13-957716090921" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User2Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "feeb2c08-97eb-4860-a489-1dd801256209", "a8b274ab-a179-4135-a471-bf9bbe018400" });

            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "Id", "Attack", "Cost", "Health", "ImageUrl", "IsSpell", "Name" },
                values: new object[,]
                {
                    { 105, 7, 5, 7, "https://limbuscompany.wiki.gg/images/LCB_Sinner_Hong_Lu_Full.png", false, "Hong Lu" },
                    { 106, 4, 2, 2, "https://limbuscompany.wiki.gg/images/LCB_Sinner_Heathcliff_Full.png", false, "Heathcliff" },
                    { 107, 6, 4, 3, "https://limbuscompany.wiki.gg/images/LCB_Sinner_Outis_Full.png", false, "Outis" },
                    { 108, 1, 2, 9, "https://limbuscompany.wiki.gg/images/LCB_Sinner_Gregor_Full.png", false, "Gregor" }
                });

            migrationBuilder.UpdateData(
                table: "StartingCards",
                keyColumn: "Id",
                keyValue: 6,
                column: "CardId",
                value: 105);

            migrationBuilder.UpdateData(
                table: "StartingCards",
                keyColumn: "Id",
                keyValue: 7,
                column: "CardId",
                value: 105);

            migrationBuilder.UpdateData(
                table: "StartingCards",
                keyColumn: "Id",
                keyValue: 8,
                column: "CardId",
                value: 106);

            migrationBuilder.UpdateData(
                table: "StartingCards",
                keyColumn: "Id",
                keyValue: 9,
                column: "CardId",
                value: 106);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 108);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "0f677a23-be23-4db7-b7db-0782126006f1", "AQAAAAIAAYagAAAAENX8Cbwgm5WOQFYGIWr5oMbOZTYpi6lHHps4QRCdsJKv+bdsjE2ydAkgaO3/1tbk8A==", "cd974eff-389a-49e7-b25b-3a42dddc4cd2" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User1Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1be518f0-6857-4344-9436-9054f0483865", "a03dbba8-4631-48d0-8693-f84b0d745849" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User2Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "f21fe6a1-8637-4da7-ba32-7833275b210c", "eabd56e2-c582-4c97-bf55-6162ca40cde3" });

            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "Id", "Attack", "Cost", "Health", "ImageUrl", "IsSpell", "Name" },
                values: new object[,]
                {
                    { 5, 7, 5, 7, "https://limbuscompany.wiki.gg/images/LCB_Sinner_Hong_Lu_Full.png", false, "Hong Lu" },
                    { 6, 4, 2, 2, "https://limbuscompany.wiki.gg/images/LCB_Sinner_Heathcliff_Full.png", false, "Heathcliff" },
                    { 7, 6, 4, 3, "https://limbuscompany.wiki.gg/images/LCB_Sinner_Outis_Full.png", false, "Outis" },
                    { 8, 1, 2, 9, "https://limbuscompany.wiki.gg/images/LCB_Sinner_Gregor_Full.png", false, "Gregor" }
                });

            migrationBuilder.UpdateData(
                table: "StartingCards",
                keyColumn: "Id",
                keyValue: 6,
                column: "CardId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StartingCards",
                keyColumn: "Id",
                keyValue: 7,
                column: "CardId",
                value: 5);

            migrationBuilder.UpdateData(
                table: "StartingCards",
                keyColumn: "Id",
                keyValue: 8,
                column: "CardId",
                value: 6);

            migrationBuilder.UpdateData(
                table: "StartingCards",
                keyColumn: "Id",
                keyValue: 9,
                column: "CardId",
                value: 6);
        }
    }
}
