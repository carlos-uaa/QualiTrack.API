using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class PirCompanyUpdt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompanyID",
                table: "PIR",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PIR_CompanyID",
                table: "PIR",
                column: "CompanyID");

            migrationBuilder.AddForeignKey(
                name: "FK_PIR_Companies_CompanyID",
                table: "PIR",
                column: "CompanyID",
                principalTable: "Companies",
                principalColumn: "CompanyID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PIR_Companies_CompanyID",
                table: "PIR");

            migrationBuilder.DropIndex(
                name: "IX_PIR_CompanyID",
                table: "PIR");

            migrationBuilder.DropColumn(
                name: "CompanyID",
                table: "PIR");
        }
    }
}
