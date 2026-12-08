using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eCampus.web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserToEtudiant : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enseignants_AspNetUsers_ApplicationUserId",
                table: "Enseignants");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Etudiants",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Etudiants_ApplicationUserId",
                table: "Etudiants",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Enseignants_AspNetUsers_ApplicationUserId",
                table: "Enseignants",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Etudiants_AspNetUsers_ApplicationUserId",
                table: "Etudiants",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Enseignants_AspNetUsers_ApplicationUserId",
                table: "Enseignants");

            migrationBuilder.DropForeignKey(
                name: "FK_Etudiants_AspNetUsers_ApplicationUserId",
                table: "Etudiants");

            migrationBuilder.DropIndex(
                name: "IX_Etudiants_ApplicationUserId",
                table: "Etudiants");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Etudiants");

            migrationBuilder.AddForeignKey(
                name: "FK_Enseignants_AspNetUsers_ApplicationUserId",
                table: "Enseignants",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
