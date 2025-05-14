using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace General.Migrations
{
    /// <inheritdoc />
    public partial class inital : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FacultyModel",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FacultyModel", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EducationDocumentTypeModels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    EducationLevelId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationDocumentTypeModels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EducationLevelModels",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    EducationDocumentTypeModelId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationLevelModels", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationLevelModels_EducationDocumentTypeModels_EducationD~",
                        column: x => x.EducationDocumentTypeModelId,
                        principalTable: "EducationDocumentTypeModels",
                        principalColumn: "Id");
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
                    EducationLevelId = table.Column<Guid>(type: "uuid", nullable: false)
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
                        name: "FK_EducationProgramModels_FacultyModel_FacultyId",
                        column: x => x.FacultyId,
                        principalTable: "FacultyModel",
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
                    managerId = table.Column<Guid>(type: "uuid", nullable: false),
                    priority = table.Column<int>(type: "integer", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_EducationDocumentTypeModels_EducationLevelId",
                table: "EducationDocumentTypeModels",
                column: "EducationLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationLevelModels_EducationDocumentTypeModelId",
                table: "EducationLevelModels",
                column: "EducationDocumentTypeModelId");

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

            migrationBuilder.AddForeignKey(
                name: "FK_EducationDocumentTypeModels_EducationLevelModels_EducationL~",
                table: "EducationDocumentTypeModels",
                column: "EducationLevelId",
                principalTable: "EducationLevelModels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EducationDocumentTypeModels_EducationLevelModels_EducationL~",
                table: "EducationDocumentTypeModels");

            migrationBuilder.DropTable(
                name: "EntrantPrograms");

            migrationBuilder.DropTable(
                name: "EducationProgramModels");

            migrationBuilder.DropTable(
                name: "FacultyModel");

            migrationBuilder.DropTable(
                name: "EducationLevelModels");

            migrationBuilder.DropTable(
                name: "EducationDocumentTypeModels");
        }
    }
}
