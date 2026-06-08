using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Models.Migrations
{
    /// <inheritdoc />
    public partial class IndexTOBattlefieldForSort : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Index",
                table: "PlayableCard",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "16af244e-646b-44c2-ad93-2a75a95d2326", "AQAAAAIAAYagAAAAELPv9lb/96zj9nD0LWTY7VJtMfJvoqW/hQocBKzwz4/cJ/2PwfctsVo7OBNnUclg8g==", "b34bd485-36b7-46fb-9911-ba02dc22b889" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User1Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "44bd23ff-da22-49df-908c-4d4635e025c7", "3dba471b-fb1a-42cd-8251-d94366792696" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User2Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "227745c2-a375-4a77-b406-4b414b0453dd", "b5e17590-abb6-4495-98f2-87e9a9cc8390" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Index",
                table: "PlayableCard");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5415c3a6-9e84-416f-83c7-1cfd06c67072", "AQAAAAIAAYagAAAAEJ7bY2o/PYxZgwTWQm1YibGkZTg7dfJB2SlGQEXuJAW9pGHGC0xrQnUu1EMuNNURLg==", "0a49b2b2-7632-483e-a695-fb4556170291" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User1Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "e6d00e1b-b6d2-4581-99f0-4e876aa16f97", "c33074ba-1e70-4bde-933c-d2d2af4d5c51" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User2Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "50fdc9df-f881-4952-b8dd-343ac502576b", "0c1d3768-c1e6-4fc7-8fb5-d793d8df9a72" });
        }
    }
}
