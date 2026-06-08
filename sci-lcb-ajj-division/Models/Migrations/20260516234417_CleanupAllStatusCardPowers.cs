using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Models.Migrations
{
    /// <inheritdoc />
    public partial class CleanupAllStatusCardPowers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Delete ALL CardPower entries where PowerId is POISON (6), STUNNED (7), or RAGE (10)
            // These are statuses that should be applied dynamically, not as permanent card powers
            migrationBuilder.Sql("DELETE FROM [CardPower] WHERE [PowerId] IN (6, 7, 10)");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
