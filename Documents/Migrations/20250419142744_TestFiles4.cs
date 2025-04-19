using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Documents.Migrations
{
    /// <inheritdoc />
    public partial class TestFiles4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Files",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Path = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Files", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "passports",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<int>(type: "integer", nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false),
                    IssuedByWhom = table.Column<string>(type: "text", nullable: false),
                    WhenIssued = table.Column<DateOnly>(type: "date", nullable: false),
                    FileId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_passports", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "EducationDocuments",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    EducationDocumentTypeId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationDocuments", x => x.UserId);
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

            migrationBuilder.CreateIndex(
                name: "IX_EducationDocuments_EducationDocumentTypeId",
                table: "EducationDocuments",
                column: "EducationDocumentTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationDocumentTypeModels_EducationLevelId",
                table: "EducationDocumentTypeModels",
                column: "EducationLevelId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationLevelModels_EducationDocumentTypeModelId",
                table: "EducationLevelModels",
                column: "EducationDocumentTypeModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_EducationDocuments_EducationDocumentTypeModels_EducationDoc~",
                table: "EducationDocuments",
                column: "EducationDocumentTypeId",
                principalTable: "EducationDocumentTypeModels",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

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
                name: "FK_EducationLevelModels_EducationDocumentTypeModels_EducationD~",
                table: "EducationLevelModels");

            migrationBuilder.DropTable(
                name: "EducationDocuments");

            migrationBuilder.DropTable(
                name: "Files");

            migrationBuilder.DropTable(
                name: "passports");

            migrationBuilder.DropTable(
                name: "EducationDocumentTypeModels");

            migrationBuilder.DropTable(
                name: "EducationLevelModels");
        }
    }
}
