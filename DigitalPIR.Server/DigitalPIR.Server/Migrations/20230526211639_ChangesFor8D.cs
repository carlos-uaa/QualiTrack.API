using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class ChangesFor8D : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID0",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID1",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID2",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID3",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID4",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID5",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID6",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID7",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID8",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK_FileUpload__8DFiles__8DFilesEDFID",
                table: "FileUpload");

            migrationBuilder.DropTable(
                name: "_8DFiles");

            migrationBuilder.DropIndex(
                name: "IX_FileUpload__8DFilesEDFID",
                table: "FileUpload");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_EDFID0",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_EDFID1",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_EDFID2",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_EDFID3",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_EDFID4",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_EDFID5",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_EDFID6",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_EDFID7",
                table: "_8Ds");

            migrationBuilder.DropIndex(
                name: "IX__8Ds_EDFID8",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "_8DFilesEDFID",
                table: "FileUpload");

            migrationBuilder.DropColumn(
                name: "EDFID0",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "EDFID1",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "EDFID2",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "EDFID3",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "EDFID4",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "EDFID5",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "EDFID6",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "EDFID7",
                table: "_8Ds");

            migrationBuilder.DropColumn(
                name: "EDFID8",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                name: "_8DFilesEDFID",
                table: "FileUpload",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EDFID0",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EDFID1",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EDFID2",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EDFID3",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EDFID4",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EDFID5",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EDFID6",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EDFID7",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EDFID8",
                table: "_8Ds",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "_8DFiles",
                columns: table => new
                {
                    EDFID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__8DFiles", x => x.EDFID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload__8DFilesEDFID",
                table: "FileUpload",
                column: "_8DFilesEDFID");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID0",
                table: "_8Ds",
                column: "EDFID0");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID1",
                table: "_8Ds",
                column: "EDFID1");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID2",
                table: "_8Ds",
                column: "EDFID2");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID3",
                table: "_8Ds",
                column: "EDFID3");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID4",
                table: "_8Ds",
                column: "EDFID4");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID5",
                table: "_8Ds",
                column: "EDFID5");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID6",
                table: "_8Ds",
                column: "EDFID6");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID7",
                table: "_8Ds",
                column: "EDFID7");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID8",
                table: "_8Ds",
                column: "EDFID8");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds__8DFiles_EDFID0",
                table: "_8Ds",
                column: "EDFID0",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds__8DFiles_EDFID1",
                table: "_8Ds",
                column: "EDFID1",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds__8DFiles_EDFID2",
                table: "_8Ds",
                column: "EDFID2",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds__8DFiles_EDFID3",
                table: "_8Ds",
                column: "EDFID3",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds__8DFiles_EDFID4",
                table: "_8Ds",
                column: "EDFID4",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds__8DFiles_EDFID5",
                table: "_8Ds",
                column: "EDFID5",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds__8DFiles_EDFID6",
                table: "_8Ds",
                column: "EDFID6",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds__8DFiles_EDFID7",
                table: "_8Ds",
                column: "EDFID7",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds__8DFiles_EDFID8",
                table: "_8Ds",
                column: "EDFID8",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload__8DFiles__8DFilesEDFID",
                table: "FileUpload",
                column: "_8DFilesEDFID",
                principalTable: "_8DFiles",
                principalColumn: "EDFID");
        }
    }
}
