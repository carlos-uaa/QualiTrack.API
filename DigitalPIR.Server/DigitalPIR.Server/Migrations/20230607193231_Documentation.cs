using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class Documentation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PIRID1",
                table: "FileUpload",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_PIRID1",
                table: "FileUpload",
                column: "PIRID1");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_PIR_PIRID1",
                table: "FileUpload",
                column: "PIRID1",
                principalTable: "PIR",
                principalColumn: "PIRID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileUpload_PIR_PIRID1",
                table: "FileUpload");

            migrationBuilder.DropIndex(
                name: "IX_FileUpload_PIRID1",
                table: "FileUpload");

            migrationBuilder.DropColumn(
                name: "PIRID1",
                table: "FileUpload");
        }
    }
}
