using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace General.Migrations
{
    /// <inheritdoc />
    public partial class Intitial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EducationLevelModels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationLevelModels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Faculties",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faculties", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ImportStatuses",
                columns: table => new
                {
                    importType = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false),
                    progres = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ImportStatuses", x => x.importType);
                });

            migrationBuilder.CreateTable(
                name: "EducationDocumentTypeModels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    EducationLevelId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationDocumentTypeModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationDocumentTypeModels_EducationLevelModels_EducationL~",
                        column: x => x.EducationLevelId,
                        principalTable: "EducationLevelModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EducationProgramModels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Code = table.Column<string>(type: "text", nullable: true),
                    Language = table.Column<string>(type: "text", nullable: false),
                    EducationForm = table.Column<string>(type: "text", nullable: false),
                    FacultyId = table.Column<Guid>(type: "uuid", nullable: false),
                    EducationLevelId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationProgramModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationProgramModels_EducationLevelModels_EducationLevelId",
                        column: x => x.EducationLevelId,
                        principalTable: "EducationLevelModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EducationProgramModels_Faculties_FacultyId",
                        column: x => x.FacultyId,
                        principalTable: "Faculties",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EducationDocumentTypeModelEducationLevelModel",
                columns: table => new
                {
                    EducationDocumentTypeModelsId = table.Column<Guid>(type: "uuid", nullable: false),
                    NextEducationLevelsId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationDocumentTypeModelEducationLevelModel", x => new { x.EducationDocumentTypeModelsId, x.NextEducationLevelsId });
                    table.ForeignKey(
                        name: "FK_EducationDocumentTypeModelEducationLevelModel_EducationDocu~",
                        column: x => x.EducationDocumentTypeModelsId,
                        principalTable: "EducationDocumentTypeModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EducationDocumentTypeModelEducationLevelModel_EducationLeve~",
                        column: x => x.NextEducationLevelsId,
                        principalTable: "EducationLevelModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EntrantPrograms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProgramId = table.Column<Guid>(type: "uuid", nullable: false),
                    entrantId = table.Column<Guid>(type: "uuid", nullable: false),
                    managerId = table.Column<Guid>(type: "uuid", nullable: true),
                    priority = table.Column<int>(type: "integer", nullable: false),
                    EntranceStatus = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntrantPrograms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntrantPrograms_EducationProgramModels_ProgramId",
                        column: x => x.ProgramId,
                        principalTable: "EducationProgramModels",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "ImportStatuses",
                columns: new[] { "importType", "progres", "status" },
                values: new object[,]
                {
                    { 0, 0, 0 },
                    { 1, 0, 0 },
                    { 2, 0, 0 },
                    { 3, 0, 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_EducationDocumentTypeModelEducationLevelModel_NextEducation~",
                table: "EducationDocumentTypeModelEducationLevelModel",
                column: "NextEducationLevelsId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationDocumentTypeModels_EducationLevelId",
                table: "EducationDocumentTypeModels",
                column: "EducationLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationProgramModels_EducationLevelId",
                table: "EducationProgramModels",
                column: "EducationLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationProgramModels_FacultyId",
                table: "EducationProgramModels",
                column: "FacultyId");

            migrationBuilder.CreateIndex(
                name: "IX_EntrantPrograms_ProgramId",
                table: "EntrantPrograms",
                column: "ProgramId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EducationDocumentTypeModelEducationLevelModel");

            migrationBuilder.DropTable(
                name: "EntrantPrograms");

            migrationBuilder.DropTable(
                name: "ImportStatuses");

            migrationBuilder.DropTable(
                name: "EducationDocumentTypeModels");

            migrationBuilder.DropTable(
                name: "EducationProgramModels");

            migrationBuilder.DropTable(
                name: "EducationLevelModels");

            migrationBuilder.DropTable(
                name: "Faculties");
        }
    }
}
