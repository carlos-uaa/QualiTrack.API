using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class RelationsUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartsMaster_Plants_PlantID",
                table: "PartsMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_PartsMaster_Suppliers_SupplierInfoSupplierID",
                table: "PartsMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_PartsMaster_Users_MotherCompanyStaffUserID",
                table: "PartsMaster");

            migrationBuilder.DropIndex(
                name: "IX_PartsMaster_CompasStaffUserID",
                table: "PartsMaster");

            migrationBuilder.DropIndex(
                name: "IX_PartsMaster_MotherCompanyStaffUserID",
                table: "PartsMaster");

            migrationBuilder.AlterColumn<int>(
                name: "SupplierInfoSupplierID",
                table: "PartsMaster",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Shop",
                table: "PartsMaster",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<int>(
                name: "PlantID",
                table: "PartsMaster",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "MotherCompanyStaffUserID",
                table: "PartsMaster",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "AditionalPartNumber",
                table: "PartsMaster",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_CompasStaffUserID",
                table: "PartsMaster",
                column: "CompasStaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_MotherCompanyStaffUserID",
                table: "PartsMaster",
                column: "MotherCompanyStaffUserID");

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_Plants_PlantID",
                table: "PartsMaster",
                column: "PlantID",
                principalTable: "Plants",
                principalColumn: "PlantID");

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_Suppliers_SupplierInfoSupplierID",
                table: "PartsMaster",
                column: "SupplierInfoSupplierID",
                principalTable: "Suppliers",
                principalColumn: "SupplierID");

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_Users_MotherCompanyStaffUserID",
                table: "PartsMaster",
                column: "MotherCompanyStaffUserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartsMaster_Plants_PlantID",
                table: "PartsMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_PartsMaster_Suppliers_SupplierInfoSupplierID",
                table: "PartsMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_PartsMaster_Users_MotherCompanyStaffUserID",
                table: "PartsMaster");

            migrationBuilder.DropIndex(
                name: "IX_PartsMaster_CompasStaffUserID",
                table: "PartsMaster");

            migrationBuilder.DropIndex(
                name: "IX_PartsMaster_MotherCompanyStaffUserID",
                table: "PartsMaster");

            migrationBuilder.AlterColumn<int>(
                name: "SupplierInfoSupplierID",
                table: "PartsMaster",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Shop",
                table: "PartsMaster",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "PlantID",
                table: "PartsMaster",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "MotherCompanyStaffUserID",
                table: "PartsMaster",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AditionalPartNumber",
                table: "PartsMaster",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_CompasStaffUserID",
                table: "PartsMaster",
                column: "CompasStaffUserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_MotherCompanyStaffUserID",
                table: "PartsMaster",
                column: "MotherCompanyStaffUserID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_Plants_PlantID",
                table: "PartsMaster",
                column: "PlantID",
                principalTable: "Plants",
                principalColumn: "PlantID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_Suppliers_SupplierInfoSupplierID",
                table: "PartsMaster",
                column: "SupplierInfoSupplierID",
                principalTable: "Suppliers",
                principalColumn: "SupplierID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_Users_MotherCompanyStaffUserID",
                table: "PartsMaster",
                column: "MotherCompanyStaffUserID",
                principalTable: "Users",
                principalColumn: "UserID");
        }
    }
}
