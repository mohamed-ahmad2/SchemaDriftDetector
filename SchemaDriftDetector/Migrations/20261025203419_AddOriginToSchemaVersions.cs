using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchemaDriftDetector.Migrations
{
    /// <inheritdoc />
    public partial class AddOriginToSchemaVersions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Origin",
                table: "SchemaVersions",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Origin",
                table: "SchemaVersions");
        }
    }
}
