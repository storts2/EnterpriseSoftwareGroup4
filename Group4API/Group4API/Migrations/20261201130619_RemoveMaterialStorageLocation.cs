using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group4API.Migrations
{
    /// <inheritdoc />
    public partial class RemoveMaterialStorageLocation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StorageLocation",
                table: "Materials");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
