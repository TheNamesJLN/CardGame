using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Models.Migrations
{
    /// <inheritdoc />
    public partial class RemoveStatusCardPowersFromSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Delete all CardPower entries where PowerId is POISON (6), STUNNED (7), or RAGE (10)
            // since these are statuses, not permanent card powers
            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 7);

            // Also delete any other CardPower entries with these problematic power IDs
            migrationBuilder.Sql("DELETE FROM [CardPower] WHERE [PowerId] IN (6, 7, 10)");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5c49eee2-d8b7-43b6-a435-e18763652e36", "AQAAAAIAAYagAAAAEGcqd6HdzUJiztjoZhlEtuARerNmgeIVLGb0uYSI4U90LmhofSYsLOWASMqyYshL1Q==", "5bf9f704-4a33-4e6f-9dfb-c6a955c8fcd1" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User1Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "b792a0ad-231b-4dc6-a2a0-0b493e8b9feb", "acdf5f75-e8a7-4cdc-98b7-e69ef4a61969" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User2Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "aaa15657-11c4-444b-b563-e9f33a179656", "6e269419-4f2f-4f9a-85b1-ad6474976cec" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "47b8287a-dd2c-46c6-87fd-5aed463978ab", "AQAAAAIAAYagAAAAEKHnymW8uf0Q0cQ9uyxv2M4AOIaNDjcKqu9Ls6B/lMzcAXMYXOCQu8lIGqOOI+q6ZQ==", "06b60c79-1006-4ee5-a474-18e776417231" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User1Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "4d02e395-062a-4bc4-981f-8eed2fa0d29c", "dbc84e77-02f9-4c5a-80c0-6983562f46a9" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User2Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "230d1ca4-682a-4fcb-85c5-35afc954662e", "97c51d37-85ee-4ef8-92b6-30a0e886ef9c" });
        }
    }
}
