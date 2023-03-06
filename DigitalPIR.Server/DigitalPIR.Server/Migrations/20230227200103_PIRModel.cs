using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class PIRModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ModelID",
                table: "PIR",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PIR_ModelID",
                table: "PIR",
                column: "ModelID");

            migrationBuilder.AddForeignKey(
                name: "FK_PIR_VehicleModels_ModelID",
                table: "PIR",
                column: "ModelID",
                principalTable: "VehicleModels",
                principalColumn: "ModelID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PIR_VehicleModels_ModelID",
                table: "PIR");

            migrationBuilder.DropIndex(
                name: "IX_PIR_ModelID",
                table: "PIR");

            migrationBuilder.DropColumn(
                name: "ModelID",
                table: "PIR");
        }
    }
}
