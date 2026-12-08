using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eCampus.web.Data.Migrations
{
    /// <inheritdoc />
    public partial class AjoutModulesEPresenceEBabillard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppelsSeance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SeanceId = table.Column<int>(type: "INTEGER", nullable: false),
                    EnseignantId = table.Column<int>(type: "INTEGER", nullable: false),
                    DateOuverture = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EstCloture = table.Column<bool>(type: "INTEGER", nullable: false),
                    DateCloture = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppelsSeance", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppelsSeance_Enseignants_EnseignantId",
                        column: x => x.EnseignantId,
                        principalTable: "Enseignants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AppelsSeance_Seances_SeanceId",
                        column: x => x.SeanceId,
                        principalTable: "Seances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Publications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titre = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    NomFichier = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    CheminFichier = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    TailleOctets = table.Column<long>(type: "INTEGER", nullable: false),
                    AuteurId = table.Column<string>(type: "TEXT", nullable: false),
                    ClasseId = table.Column<int>(type: "INTEGER", nullable: true),
                    MatiereId = table.Column<int>(type: "INTEGER", nullable: true),
                    ProgrammeId = table.Column<int>(type: "INTEGER", nullable: true),
                    ProfilCible = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    DatePublication = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DateExpiration = table.Column<DateTime>(type: "TEXT", nullable: true),
                    EstArchivee = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Publications_AspNetUsers_AuteurId",
                        column: x => x.AuteurId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Publications_Classes_ClasseId",
                        column: x => x.ClasseId,
                        principalTable: "Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Publications_Matieres_MatiereId",
                        column: x => x.MatiereId,
                        principalTable: "Matieres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Publications_Programmes_ProgrammeId",
                        column: x => x.ProgrammeId,
                        principalTable: "Programmes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Presences",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    AppelSeanceId = table.Column<int>(type: "INTEGER", nullable: false),
                    EtudiantId = table.Column<int>(type: "INTEGER", nullable: false),
                    Statut = table.Column<int>(type: "INTEGER", nullable: false),
                    Motif = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    DateEnregistrement = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Presences", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Presences_AppelsSeance_AppelSeanceId",
                        column: x => x.AppelSeanceId,
                        principalTable: "AppelsSeance",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Presences_Etudiants_EtudiantId",
                        column: x => x.EtudiantId,
                        principalTable: "Etudiants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppelsSeance_EnseignantId",
                table: "AppelsSeance",
                column: "EnseignantId");

            migrationBuilder.CreateIndex(
                name: "IX_AppelsSeance_SeanceId",
                table: "AppelsSeance",
                column: "SeanceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Presences_AppelSeanceId_EtudiantId",
                table: "Presences",
                columns: new[] { "AppelSeanceId", "EtudiantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Presences_EtudiantId",
                table: "Presences",
                column: "EtudiantId");

            migrationBuilder.CreateIndex(
                name: "IX_Publications_AuteurId",
                table: "Publications",
                column: "AuteurId");

            migrationBuilder.CreateIndex(
                name: "IX_Publications_ClasseId",
                table: "Publications",
                column: "ClasseId");

            migrationBuilder.CreateIndex(
                name: "IX_Publications_DatePublication",
                table: "Publications",
                column: "DatePublication");

            migrationBuilder.CreateIndex(
                name: "IX_Publications_MatiereId",
                table: "Publications",
                column: "MatiereId");

            migrationBuilder.CreateIndex(
                name: "IX_Publications_ProgrammeId",
                table: "Publications",
                column: "ProgrammeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Presences");

            migrationBuilder.DropTable(
                name: "Publications");

            migrationBuilder.DropTable(
                name: "AppelsSeance");
        }
    }
}
