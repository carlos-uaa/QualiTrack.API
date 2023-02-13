
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class SupplierUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactGroups_Suppliers_SupplierID",
                table: "ContactGroups");

            migrationBuilder.DropIndex(
                name: "IX_ContactGroups_SupplierID",
                table: "ContactGroups");

            migrationBuilder.AlterColumn<int>(
                name: "SupplierID",
                table: "ContactGroups",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_ContactGroups_SupplierID",
                table: "ContactGroups",
                column: "SupplierID",
                unique: true,
                filter: "[SupplierID] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactGroups_Suppliers_SupplierID",
                table: "ContactGroups",
                column: "SupplierID",
                principalTable: "Suppliers",
                principalColumn: "SupplierID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactGroups_Suppliers_SupplierID",
                table: "ContactGroups");

            migrationBuilder.DropIndex(
                name: "IX_ContactGroups_SupplierID",
                table: "ContactGroups");

            migrationBuilder.AlterColumn<int>(
                name: "SupplierID",
                table: "ContactGroups",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactGroups_SupplierID",
                table: "ContactGroups",
                column: "SupplierID",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ContactGroups_Suppliers_SupplierID",
                table: "ContactGroups",
                column: "SupplierID",
                principalTable: "Suppliers",
                principalColumn: "SupplierID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
