using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Models.Migrations
{
    /// <inheritdoc />
    public partial class AddIsSpellToCard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSpell",
                table: "Cards",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "2615dde5-0dab-4a2c-a946-f7e9240c5278", "AQAAAAIAAYagAAAAEDG3mw1ZjdA6IZ7bNJVHShb6XxPo6bq4DmlPKKQL+3a7NLPyKXmbt9ugdg87lKF3lw==", "ea199908-b337-4c83-82ec-dfac0e611ecc" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User1Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "95ecd8d6-656a-4145-9b99-42b841dafbce", "f763aa88-98c5-4ce8-be09-6ff8146f05f7" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User2Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "91de6607-5604-458f-a619-e1b99a604d6f", "d71d2b38-b34f-472c-b22f-69a1345ed2e0" });

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 1,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 2,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 3,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 4,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 5,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 6,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 7,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 8,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 9,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 10,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 11,
                column: "IsSpell",
                value: false);

            migrationBuilder.UpdateData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 12,
                column: "IsSpell",
                value: false);

            migrationBuilder.InsertData(
                table: "Power",
                columns: new[] { "Id", "Name", "Description", "IconURL" },
                values: new object[,]
                {
                    { 8, "EARTHQUAKE", "Earthquake X inflige X dégâts à toutes les cartes en jeu.", "https://api.iconify.design/game-icons/earth-crack.svg?color=white" },
                    { 9, "RANDOM PAIN", "Random Pain inflige 1 à 6 dégâts à une carte adverse aléatoire.", "https://api.iconify.design/game-icons/dice-six-faces-six.svg?color=white" }
                });

            migrationBuilder.InsertData(
                table: "Cards",
                columns: new[] { "Id", "Name", "Attack", "Health", "Cost", "ImageUrl", "IsSpell" },
                values: new object[,]
                {
                    { 13, "Earthquake", 0, 0, 2, "/images/Earthquake.png", true },
                    { 14, "Random Pain", 0, 0, 2, "/images/RandomPain.png", true }
                });

            migrationBuilder.InsertData(
                table: "CardPower",
                columns: new[] { "Id", "CardId", "PowerId", "Value" },
                values: new object[,]
                {
                    { 8, 13, 8, 2 },
                    { 9, 14, 9, 0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "CardPower",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Cards",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Power",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Power",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DropColumn(
                name: "IsSpell",
                table: "Cards");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11111111-1111-1111-1111-111111111111",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "91de6607-5604-458f-a619-e1b99a604d6f", "AQAAAAIAAYagAAAAEF+Bsx34EVy4oyD05UqbxyVRVyIWD9dmusdN2Wap6BT8fJcP3D9QfzTvd8GOMrIwgA==", "7890506e-4174-4b9c-b7fc-f890efb94a14" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User1Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "dce3d1af-666c-4a2b-830a-7d06d7fcfc59", "e5699697-fb46-44e8-b25c-02dc52d412cb" });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "User2Id",
                columns: new[] { "ConcurrencyStamp", "SecurityStamp" },
                values: new object[] { "be3f0056-6089-4776-ad82-30200426b519", "3c765096-963c-430a-a646-5d5e276c97bf" });
        }
    }
}
