using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace eCampus.web.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AnneesAcademiques",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Libelle = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    DateDebut = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    DateFin = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    EstActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AnneesAcademiques", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Nom = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Prenom = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    MustChangePassword = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Matieres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Libelle = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Matieres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Niveaux",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Libelle = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Niveaux", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Semestres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Libelle = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    AnneeAcademiqueId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Semestres", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Semestres_AnneesAcademiques_AnneeAcademiqueId",
                        column: x => x.AnneeAcademiqueId,
                        principalTable: "AnneesAcademiques",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Annonces",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titre = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Contenu = table.Column<string>(type: "TEXT", maxLength: 5000, nullable: false),
                    AuteurUserId = table.Column<string>(type: "TEXT", nullable: false),
                    PublieeLeUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Annonces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Annonces_AspNetUsers_AuteurUserId",
                        column: x => x.AuteurUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Enseignants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enseignants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enseignants_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Etudiants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    Matricule = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etudiants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Etudiants_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Classes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Libelle = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    NiveauId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Classes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Classes_Niveaux_NiveauId",
                        column: x => x.NiveauId,
                        principalTable: "Niveaux",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Programmes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MatiereId = table.Column<int>(type: "INTEGER", nullable: false),
                    NiveauId = table.Column<int>(type: "INTEGER", nullable: false),
                    SemestreId = table.Column<int>(type: "INTEGER", nullable: false),
                    AnneeAcademiqueId = table.Column<int>(type: "INTEGER", nullable: false),
                    Code = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    EstActif = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Programmes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Programmes_AnneesAcademiques_AnneeAcademiqueId",
                        column: x => x.AnneeAcademiqueId,
                        principalTable: "AnneesAcademiques",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Programmes_Matieres_MatiereId",
                        column: x => x.MatiereId,
                        principalTable: "Matieres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Programmes_Niveaux_NiveauId",
                        column: x => x.NiveauId,
                        principalTable: "Niveaux",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Programmes_Semestres_SemestreId",
                        column: x => x.SemestreId,
                        principalTable: "Semestres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AlertesAbsence",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EtudiantId = table.Column<int>(type: "INTEGER", nullable: false),
                    AnneeAcademiqueId = table.Column<int>(type: "INTEGER", nullable: false),
                    CumulHeuresAbsence = table.Column<double>(type: "REAL", nullable: false),
                    SeuilHeures = table.Column<int>(type: "INTEGER", nullable: false),
                    DeclencheeLeUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    EstConsultee = table.Column<bool>(type: "INTEGER", nullable: false),
                    ConsulteLeUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ConsulteParUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertesAbsence", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AlertesAbsence_AnneesAcademiques_AnneeAcademiqueId",
                        column: x => x.AnneeAcademiqueId,
                        principalTable: "AnneesAcademiques",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AlertesAbsence_Etudiants_EtudiantId",
                        column: x => x.EtudiantId,
                        principalTable: "Etudiants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Inscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EtudiantId = table.Column<int>(type: "INTEGER", nullable: false),
                    ClasseId = table.Column<int>(type: "INTEGER", nullable: false),
                    AnneeAcademiqueId = table.Column<int>(type: "INTEGER", nullable: false),
                    DateInscription = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Inscriptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Inscriptions_AnneesAcademiques_AnneeAcademiqueId",
                        column: x => x.AnneeAcademiqueId,
                        principalTable: "AnneesAcademiques",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Inscriptions_Classes_ClasseId",
                        column: x => x.ClasseId,
                        principalTable: "Classes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Inscriptions_Etudiants_EtudiantId",
                        column: x => x.EtudiantId,
                        principalTable: "Etudiants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AffectationsEnseignants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EnseignantId = table.Column<int>(type: "INTEGER", nullable: false),
                    ProgrammeId = table.Column<int>(type: "INTEGER", nullable: false),
                    DateDebut = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    DateFin = table.Column<DateOnly>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AffectationsEnseignants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AffectationsEnseignants_Enseignants_EnseignantId",
                        column: x => x.EnseignantId,
                        principalTable: "Enseignants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AffectationsEnseignants_Programmes_ProgrammeId",
                        column: x => x.ProgrammeId,
                        principalTable: "Programmes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CahiersTextes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProgrammeId = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CahiersTextes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CahiersTextes_Programmes_ProgrammeId",
                        column: x => x.ProgrammeId,
                        principalTable: "Programmes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProgrammesHebdomadaires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProgrammeId = table.Column<int>(type: "INTEGER", nullable: false),
                    SemaineDebut = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    SemaineFin = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    EstPublie = table.Column<bool>(type: "INTEGER", nullable: false),
                    PublieLeUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    PublieParUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProgrammesHebdomadaires", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProgrammesHebdomadaires_AspNetUsers_PublieParUserId",
                        column: x => x.PublieParUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProgrammesHebdomadaires_Programmes_ProgrammeId",
                        column: x => x.ProgrammeId,
                        principalTable: "Programmes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Seances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProgrammeHebdomadaireId = table.Column<int>(type: "INTEGER", nullable: false),
                    DateSeance = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    HeureDebut = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    HeureFin = table.Column<TimeOnly>(type: "TEXT", nullable: false),
                    Salle = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    EnseignantId = table.Column<int>(type: "INTEGER", nullable: false),
                    EstPublie = table.Column<bool>(type: "INTEGER", nullable: false),
                    PublieLeUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    PublieParUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Seances", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Seances_AspNetUsers_PublieParUserId",
                        column: x => x.PublieParUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Seances_Enseignants_EnseignantId",
                        column: x => x.EnseignantId,
                        principalTable: "Enseignants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Seances_ProgrammesHebdomadaires_ProgrammeHebdomadaireId",
                        column: x => x.ProgrammeHebdomadaireId,
                        principalTable: "ProgrammesHebdomadaires",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "EntreesCahiersTextes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CahierTexteId = table.Column<int>(type: "INTEGER", nullable: false),
                    SeanceId = table.Column<int>(type: "INTEGER", nullable: false),
                    AuteurEnseignantId = table.Column<int>(type: "INTEGER", nullable: false),
                    ContenuEnseigne = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                    ActivitesRealisees = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                    ActivitesPrevues = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: true),
                    Statut = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    SoumisLeUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    SoumisParUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntreesCahiersTextes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntreesCahiersTextes_CahiersTextes_CahierTexteId",
                        column: x => x.CahierTexteId,
                        principalTable: "CahiersTextes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EntreesCahiersTextes_Enseignants_AuteurEnseignantId",
                        column: x => x.AuteurEnseignantId,
                        principalTable: "Enseignants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_EntreesCahiersTextes_Seances_SeanceId",
                        column: x => x.SeanceId,
                        principalTable: "Seances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FeuillesPresence",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SeanceId = table.Column<int>(type: "INTEGER", nullable: false),
                    EtudiantId = table.Column<int>(type: "INTEGER", nullable: false),
                    Statut = table.Column<int>(type: "INTEGER", nullable: false),
                    HeuresAbsence = table.Column<double>(type: "REAL", nullable: false),
                    HeuresPresence = table.Column<double>(type: "REAL", nullable: false),
                    EnregistreParUserId = table.Column<string>(type: "TEXT", nullable: false),
                    EnregistreLeUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ModifieLeUtc = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ModifieParUserId = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeuillesPresence", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FeuillesPresence_AspNetUsers_EnregistreParUserId",
                        column: x => x.EnregistreParUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeuillesPresence_AspNetUsers_ModifieParUserId",
                        column: x => x.ModifieParUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeuillesPresence_Etudiants_EtudiantId",
                        column: x => x.EtudiantId,
                        principalTable: "Etudiants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FeuillesPresence_Seances_SeanceId",
                        column: x => x.SeanceId,
                        principalTable: "Seances",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DecisionsCahiersTextes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EntreeCahierTexteId = table.Column<int>(type: "INTEGER", nullable: false),
                    TypeDecision = table.Column<int>(type: "INTEGER", nullable: false),
                    Commentaire = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                    AuteurUserId = table.Column<string>(type: "TEXT", nullable: false),
                    DateDecisionUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DecisionsCahiersTextes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DecisionsCahiersTextes_AspNetUsers_AuteurUserId",
                        column: x => x.AuteurUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DecisionsCahiersTextes_EntreesCahiersTextes_EntreeCahierTexteId",
                        column: x => x.EntreeCahierTexteId,
                        principalTable: "EntreesCahiersTextes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CorrectionsPresence",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FeuillePresenceId = table.Column<int>(type: "INTEGER", nullable: false),
                    AncienStatut = table.Column<int>(type: "INTEGER", nullable: false),
                    AnciennesHeuresAbsence = table.Column<double>(type: "REAL", nullable: false),
                    AnciennesHeuresPresence = table.Column<double>(type: "REAL", nullable: false),
                    NouveauStatut = table.Column<int>(type: "INTEGER", nullable: false),
                    NouvellesHeuresAbsence = table.Column<double>(type: "REAL", nullable: false),
                    NouvellesHeuresPresence = table.Column<double>(type: "REAL", nullable: false),
                    AuteurUserId = table.Column<string>(type: "TEXT", nullable: false),
                    DateCorrectionUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Motif = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CorrectionsPresence", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CorrectionsPresence_AspNetUsers_AuteurUserId",
                        column: x => x.AuteurUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CorrectionsPresence_FeuillesPresence_FeuillePresenceId",
                        column: x => x.FeuillePresenceId,
                        principalTable: "FeuillesPresence",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AffectationsEnseignants_EnseignantId_ProgrammeId",
                table: "AffectationsEnseignants",
                columns: new[] { "EnseignantId", "ProgrammeId" },
                unique: true,
                filter: "[DateFin] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AffectationsEnseignants_EnseignantId_ProgrammeId_DateDebut",
                table: "AffectationsEnseignants",
                columns: new[] { "EnseignantId", "ProgrammeId", "DateDebut" });

            migrationBuilder.CreateIndex(
                name: "IX_AffectationsEnseignants_ProgrammeId",
                table: "AffectationsEnseignants",
                column: "ProgrammeId");

            migrationBuilder.CreateIndex(
                name: "IX_AlertesAbsence_AnneeAcademiqueId",
                table: "AlertesAbsence",
                column: "AnneeAcademiqueId");

            migrationBuilder.CreateIndex(
                name: "IX_AlertesAbsence_EtudiantId_AnneeAcademiqueId",
                table: "AlertesAbsence",
                columns: new[] { "EtudiantId", "AnneeAcademiqueId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AnneesAcademiques_EstActive",
                table: "AnneesAcademiques",
                column: "EstActive",
                unique: true,
                filter: "[EstActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_AnneesAcademiques_Libelle",
                table: "AnneesAcademiques",
                column: "Libelle",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Annonces_AuteurUserId",
                table: "Annonces",
                column: "AuteurUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Annonces_PublieeLeUtc",
                table: "Annonces",
                column: "PublieeLeUtc");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CahiersTextes_ProgrammeId",
                table: "CahiersTextes",
                column: "ProgrammeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Classes_NiveauId_Libelle",
                table: "Classes",
                columns: new[] { "NiveauId", "Libelle" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CorrectionsPresence_AuteurUserId",
                table: "CorrectionsPresence",
                column: "AuteurUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CorrectionsPresence_FeuillePresenceId_DateCorrectionUtc",
                table: "CorrectionsPresence",
                columns: new[] { "FeuillePresenceId", "DateCorrectionUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_DecisionsCahiersTextes_AuteurUserId",
                table: "DecisionsCahiersTextes",
                column: "AuteurUserId");

            migrationBuilder.CreateIndex(
                name: "IX_DecisionsCahiersTextes_EntreeCahierTexteId_DateDecisionUtc",
                table: "DecisionsCahiersTextes",
                columns: new[] { "EntreeCahierTexteId", "DateDecisionUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Enseignants_UserId",
                table: "Enseignants",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EntreesCahiersTextes_AuteurEnseignantId",
                table: "EntreesCahiersTextes",
                column: "AuteurEnseignantId");

            migrationBuilder.CreateIndex(
                name: "IX_EntreesCahiersTextes_CahierTexteId",
                table: "EntreesCahiersTextes",
                column: "CahierTexteId");

            migrationBuilder.CreateIndex(
                name: "IX_EntreesCahiersTextes_SeanceId",
                table: "EntreesCahiersTextes",
                column: "SeanceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Etudiants_Matricule",
                table: "Etudiants",
                column: "Matricule",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Etudiants_UserId",
                table: "Etudiants",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FeuillesPresence_EnregistreParUserId",
                table: "FeuillesPresence",
                column: "EnregistreParUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FeuillesPresence_EtudiantId",
                table: "FeuillesPresence",
                column: "EtudiantId");

            migrationBuilder.CreateIndex(
                name: "IX_FeuillesPresence_ModifieParUserId",
                table: "FeuillesPresence",
                column: "ModifieParUserId");

            migrationBuilder.CreateIndex(
                name: "IX_FeuillesPresence_SeanceId_EtudiantId",
                table: "FeuillesPresence",
                columns: new[] { "SeanceId", "EtudiantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_AnneeAcademiqueId",
                table: "Inscriptions",
                column: "AnneeAcademiqueId");

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_ClasseId",
                table: "Inscriptions",
                column: "ClasseId");

            migrationBuilder.CreateIndex(
                name: "IX_Inscriptions_EtudiantId_AnneeAcademiqueId",
                table: "Inscriptions",
                columns: new[] { "EtudiantId", "AnneeAcademiqueId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Matieres_Code",
                table: "Matieres",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Niveaux_Libelle",
                table: "Niveaux",
                column: "Libelle",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Programmes_AnneeAcademiqueId",
                table: "Programmes",
                column: "AnneeAcademiqueId");

            migrationBuilder.CreateIndex(
                name: "IX_Programmes_MatiereId_NiveauId_SemestreId_AnneeAcademiqueId",
                table: "Programmes",
                columns: new[] { "MatiereId", "NiveauId", "SemestreId", "AnneeAcademiqueId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Programmes_NiveauId",
                table: "Programmes",
                column: "NiveauId");

            migrationBuilder.CreateIndex(
                name: "IX_Programmes_SemestreId",
                table: "Programmes",
                column: "SemestreId");

            migrationBuilder.CreateIndex(
                name: "IX_ProgrammesHebdomadaires_ProgrammeId_SemaineDebut_SemaineFin",
                table: "ProgrammesHebdomadaires",
                columns: new[] { "ProgrammeId", "SemaineDebut", "SemaineFin" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProgrammesHebdomadaires_PublieParUserId",
                table: "ProgrammesHebdomadaires",
                column: "PublieParUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Seances_EnseignantId",
                table: "Seances",
                column: "EnseignantId");

            migrationBuilder.CreateIndex(
                name: "IX_Seances_ProgrammeHebdomadaireId_DateSeance_HeureDebut_EnseignantId",
                table: "Seances",
                columns: new[] { "ProgrammeHebdomadaireId", "DateSeance", "HeureDebut", "EnseignantId" });

            migrationBuilder.CreateIndex(
                name: "IX_Seances_PublieParUserId",
                table: "Seances",
                column: "PublieParUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Semestres_AnneeAcademiqueId_Libelle",
                table: "Semestres",
                columns: new[] { "AnneeAcademiqueId", "Libelle" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AffectationsEnseignants");

            migrationBuilder.DropTable(
                name: "AlertesAbsence");

            migrationBuilder.DropTable(
                name: "Annonces");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "CorrectionsPresence");

            migrationBuilder.DropTable(
                name: "DecisionsCahiersTextes");

            migrationBuilder.DropTable(
                name: "Inscriptions");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "FeuillesPresence");

            migrationBuilder.DropTable(
                name: "EntreesCahiersTextes");

            migrationBuilder.DropTable(
                name: "Classes");

            migrationBuilder.DropTable(
                name: "Etudiants");

            migrationBuilder.DropTable(
                name: "CahiersTextes");

            migrationBuilder.DropTable(
                name: "Seances");

            migrationBuilder.DropTable(
                name: "Enseignants");

            migrationBuilder.DropTable(
                name: "ProgrammesHebdomadaires");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Programmes");

            migrationBuilder.DropTable(
                name: "Matieres");

            migrationBuilder.DropTable(
                name: "Niveaux");

            migrationBuilder.DropTable(
                name: "Semestres");

            migrationBuilder.DropTable(
                name: "AnneesAcademiques");
        }
    }
}
