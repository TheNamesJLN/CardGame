using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Models.Migrations
{
    /// <inheritdoc />
    public partial class AddStatusCardPowersToSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "a6bab2ae-aa56-4198-82aa-c2e8ab2c759e", "AQAAAAIAAYagAAAAEI3//z9P5c/Hc2HNpoTGlhlbM7+ytYTd4erW6kPsHQXZh9sn2shqAM5uTB4CGaoTBQ==", "611a4344-5b76-4030-ae45-f3904f92e28b" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User1Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "9118c1e3-bb31-459b-b521-f0b9ebf8be56", "6c9c55ad-e06d-4aab-867f-ddb8e5b43d57" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User2Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "1fa16184-a25d-49b9-8d14-e8894d44b4fb", "91d85c30-5633-4186-9fa2-606664dc2b28" });

            migrationBuilder.InsertData(
                table: "CardPower",
                columns: new[] { "Id", "CardId", "PowerId", "Value" },
                values: new object[,]
                {
                    { 10, 105, 6, 2 },
                    { 11, 106, 7, 2 },
                    { 12, 107, 10, 1 },
                    { 13, 108, 5, 1 },
                    { 14, 13, 8, 2 },
                    { 15, 14, 9, 0 }
                });

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 13,
                column: "ImageUrl",
                value: "/images/Earthquake.png");

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 14,
                column: "ImageUrl",
                value: "/images/RandomPain.png");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 15);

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
                table: "CardPower",
                columns: new[] { "Id", "CardId", "PowerId", "Value" },
                values: new object[,]
                {
                    { 8, 13, 8, 2 },
                    { 9, 14, 9, 0 }
                });

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 13,
                column: "ImageUrl",
                value: "https://api.iconify.design/game-icons/earth-crack.svg?color=white");

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 14,
                column: "ImageUrl",
                value: "https://api.iconify.design/game-icons/dice-six-faces-six.svg?color=white");
        }
    }
}
