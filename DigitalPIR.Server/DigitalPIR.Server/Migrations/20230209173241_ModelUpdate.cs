using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class ModelUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartsMaster_VehicleModels_ModelID",
                table: "PartsMaster");

            migrationBuilder.AddColumn<int>(
                name: "CompanyID",
                table: "VehicleModels",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "ModelID",
                table: "PartsMaster",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_CompanyID",
                table: "VehicleModels",
                column: "CompanyID");

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_VehicleModels_ModelID",
                table: "PartsMaster",
                column: "ModelID",
                principalTable: "VehicleModels",
                principalColumn: "ModelID");

            migrationBuilder.AddForeignKey(
                name: "FK_VehicleModels_Companies_CompanyID",
                table: "VehicleModels",
                column: "CompanyID",
                principalTable: "Companies",
                principalColumn: "CompanyID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartsMaster_VehicleModels_ModelID",
                table: "PartsMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_VehicleModels_Companies_CompanyID",
                table: "VehicleModels");

            migrationBuilder.DropIndex(
                name: "IX_VehicleModels_CompanyID",
                table: "VehicleModels");

            migrationBuilder.DropColumn(
                name: "CompanyID",
                table: "VehicleModels");

            migrationBuilder.AlterColumn<int>(
                name: "ModelID",
                table: "PartsMaster",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_VehicleModels_ModelID",
                table: "PartsMaster",
                column: "ModelID",
                principalTable: "VehicleModels",
                principalColumn: "ModelID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
