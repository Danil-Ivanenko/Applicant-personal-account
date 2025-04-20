using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Documents.Migrations
{
    /// <inheritdoc />
    public partial class FileIdInEducationDocDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "FileId",
                table: "EducationDocuments",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FileId",
                table: "EducationDocuments");
        }
    }
}
