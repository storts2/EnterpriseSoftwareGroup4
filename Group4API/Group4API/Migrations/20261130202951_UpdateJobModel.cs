using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Group4API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateJobModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Materials_Jobs_JobId",
                table: "Materials");

            migrationBuilder.DropForeignKey(
                name: "FK_Tools_Jobs_JobId",
                table: "Tools");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehicles_Jobs_JobId",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Vehicles_JobId",
                table: "Vehicles");

            migrationBuilder.DropIndex(
                name: "IX_Tools_JobId",
                table: "Tools");

            migrationBuilder.DropIndex(
                name: "IX_Materials_JobId",
                table: "Materials");

            migrationBuilder.DropColumn(
                name: "JobId",
                table: "Vehicles");

            migrationBuilder.DropColumn(
                name: "JobId",
                table: "Tools");

            migrationBuilder.DropColumn(
                name: "JobId",
                table: "Materials");

            migrationBuilder.AddColumn<string>(
                name: "MaterialIds",
                table: "Jobs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "ToolIds",
                table: "Jobs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "VehicleIds",
                table: "Jobs",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaterialIds",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "ToolIds",
                table: "Jobs");

            migrationBuilder.DropColumn(
                name: "VehicleIds",
                table: "Jobs");

            migrationBuilder.AddColumn<int>(
                name: "JobId",
                table: "Vehicles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobId",
                table: "Tools",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "JobId",
                table: "Materials",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_JobId",
                table: "Vehicles",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_Tools_JobId",
                table: "Tools",
                column: "JobId");

            migrationBuilder.CreateIndex(
                name: "IX_Materials_JobId",
                table: "Materials",
                column: "JobId");

            migrationBuilder.AddForeignKey(
                name: "FK_Materials_Jobs_JobId",
                table: "Materials",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "JobId");

            migrationBuilder.AddForeignKey(
                name: "FK_Tools_Jobs_JobId",
                table: "Tools",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "JobId");

            migrationBuilder.AddForeignKey(
                name: "FK_Vehicles_Jobs_JobId",
                table: "Vehicles",
                column: "JobId",
                principalTable: "Jobs",
                principalColumn: "JobId");
        }
    }
}
