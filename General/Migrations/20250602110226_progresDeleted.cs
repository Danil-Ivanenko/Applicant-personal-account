using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace General.Migrations
{
    /// <inheritdoc />
    public partial class progresDeleted : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "progres",
                table: "ImportStatuses");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "progres",
                table: "ImportStatuses",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "ImportStatuses",
                keyColumn: "importType",
                keyValue: 0,
                column: "progres",
                value: 0);

            migrationBuilder.UpdateData(
                table: "ImportStatuses",
                keyColumn: "importType",
                keyValue: 1,
                column: "progres",
                value: 0);

            migrationBuilder.UpdateData(
                table: "ImportStatuses",
                keyColumn: "importType",
                keyValue: 2,
                column: "progres",
                value: 0);

            migrationBuilder.UpdateData(
                table: "ImportStatuses",
                keyColumn: "importType",
                keyValue: 3,
                column: "progres",
                value: 0);
        }
    }
}
