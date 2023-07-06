using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class IndividualDocumentation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PIRID2",
                table: "FileUpload",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 9,
                column: "Concept",
                value: "Pick up part from PQA quarantine area");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_PIRID2",
                table: "FileUpload",
                column: "PIRID2");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_PIR_PIRID2",
                table: "FileUpload",
                column: "PIRID2",
                principalTable: "PIR",
                principalColumn: "PIRID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileUpload_PIR_PIRID2",
                table: "FileUpload");

            migrationBuilder.DropIndex(
                name: "IX_FileUpload_PIRID2",
                table: "FileUpload");

            migrationBuilder.DropColumn(
                name: "PIRID2",
                table: "FileUpload");

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 9,
                column: "Concept",
                value: "CDCP Documentation");
        }
    }
}
