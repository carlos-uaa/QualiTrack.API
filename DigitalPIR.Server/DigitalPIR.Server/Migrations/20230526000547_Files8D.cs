using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class Files8D : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "_8DFilesEDFID",
                table: "FileUpload",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload__8DFilesEDFID",
                table: "FileUpload",
                column: "_8DFilesEDFID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload__8DFiles__8DFilesEDFID",
                table: "FileUpload",
                column: "_8DFilesEDFID",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileUpload__8DFiles__8DFilesEDFID",
                table: "FileUpload");

            migrationBuilder.DropIndex(
                name: "IX_FileUpload__8DFilesEDFID",
                table: "FileUpload");

            migrationBuilder.DropColumn(
                name: "_8DFilesEDFID",
                table: "FileUpload");
        }
    }
}
