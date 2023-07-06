using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class Part2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PartStatuses_Users_ResponsibleUserID",
                table: "PartStatuses");

            migrationBuilder.AddColumn<int>(
                name: "PartStatusStatusID",
                table: "FileUpload",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_PartStatusStatusID",
                table: "FileUpload",
                column: "PartStatusStatusID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_PartStatuses_PartStatusStatusID",
                table: "FileUpload",
                column: "PartStatusStatusID",
                principalTable: "PartStatuses",
                principalColumn: "StatusID");

            migrationBuilder.AddForeignKey(
                name: "FK_PartStatuses_Users_ResponsibleUserID",
                table: "PartStatuses",
                column: "ResponsibleUserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileUpload_PartStatuses_PartStatusStatusID",
                table: "FileUpload");

            migrationBuilder.DropForeignKey(
                name: "FK_PartStatuses_Users_ResponsibleUserID",
                table: "PartStatuses");

            migrationBuilder.DropIndex(
                name: "IX_FileUpload_PartStatusStatusID",
                table: "FileUpload");

            migrationBuilder.DropColumn(
                name: "PartStatusStatusID",
                table: "FileUpload");

            migrationBuilder.AddForeignKey(
                name: "FK_PartStatuses_Users_ResponsibleUserID",
                table: "PartStatuses",
                column: "ResponsibleUserID",
                principalTable: "Users",
                principalColumn: "UserID");
        }
    }
}
