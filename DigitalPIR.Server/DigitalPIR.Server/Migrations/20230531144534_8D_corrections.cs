using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class _8Dcorrections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__8Ds_FileUpload_FileUploadId",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_FileUploadId",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "FileUploadId",
                table: "_8Ds");

            migrationBuilder.AddColumn<int>(
                name: "FinalFileFileUploadId",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InitialFileFileUploadId",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_FinalFileFileUploadId",
                table: "_8Ds",
                column: "FinalFileFileUploadId");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_InitialFileFileUploadId",
                table: "_8Ds",
                column: "InitialFileFileUploadId");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds_FileUpload_FinalFileFileUploadId",
                table: "_8Ds",
                column: "FinalFileFileUploadId",
                principalTable: "FileUpload",
                principalColumn: "FileUploadId");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds_FileUpload_InitialFileFileUploadId",
                table: "_8Ds",
                column: "InitialFileFileUploadId",
                principalTable: "FileUpload",
                principalColumn: "FileUploadId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__8Ds_FileUpload_FinalFileFileUploadId",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds_FileUpload_InitialFileFileUploadId",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_FinalFileFileUploadId",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_InitialFileFileUploadId",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "FinalFileFileUploadId",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "InitialFileFileUploadId",
                table: "_8Ds");

            migrationBuilder.AddColumn<int>(
                name: "FileUploadId",
                table: "_8Ds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_FileUploadId",
                table: "_8Ds",
                column: "FileUploadId");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds_FileUpload_FileUploadId",
                table: "_8Ds",
                column: "FileUploadId",
                principalTable: "FileUpload",
                principalColumn: "FileUploadId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
