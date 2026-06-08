using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Models.Migrations
{
    /// <inheritdoc />
    public partial class AddMissingPowers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.InsertData(
                table: "Power",
                columns: new[] { "Id", "Name", "Description", "IconURL" },
                values: new object[,]
                {
                    { 5, "CHAOS", "Chaos inverse l'attaque et la défense de toutes les cartes sur le battlefield avant l'attaque.", "https://api.iconify.design/game-icons/chaos-star.svg?color=white" },
                    { 6, "POISON", "Poison X ajoute X de poison à la carte attaquée. Le poison inflige ensuite ses dégâts à la fin de l'activation de la carte.", "https://api.iconify.design/game-icons/poison-bottle.svg?color=white" },
                    { 7, "STUNNED", "Stunned X empêche une carte d'agir et diminue sa valeur de 1 à chaque activation ratée.", "https://api.iconify.design/game-icons/star-struck.svg?color=white" },
                    { 10, "RAGE", "Rage augmente les dégâts d'attaque d'une carte selon sa valeur de rage.", "https://api.iconify.design/game-icons/angry-eyes.svg?color=white" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Power",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Power",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Power",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Power",
                keyColumn: "Id",
                keyValue: 10);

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
        }
    }
}
