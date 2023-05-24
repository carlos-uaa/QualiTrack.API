using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class Deez : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileUpload_PIR_PirId",
                table: "FileUpload");

            migrationBuilder.RenameColumn(
                name: "PirId",
                table: "FileUpload",
                newName: "PIRID");

            migrationBuilder.RenameIndex(
                name: "IX_FileUpload_PirId",
                table: "FileUpload",
                newName: "IX_FileUpload_PIRID");

            migrationBuilder.AddColumn<int>(
                name: "PlanID",
                table: "PIR",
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

            migrationBuilder.CreateTable(
                name: "_8Ds",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    status = table.Column<int>(type: "int", nullable: false),
                    EDFID0 = table.Column<int>(type: "int", nullable: true),
                    EDFID1 = table.Column<int>(type: "int", nullable: true),
                    EDFID2 = table.Column<int>(type: "int", nullable: true),
                    EDFID3 = table.Column<int>(type: "int", nullable: true),
                    EDFID4 = table.Column<int>(type: "int", nullable: true),
                    EDFID5 = table.Column<int>(type: "int", nullable: true),
                    EDFID6 = table.Column<int>(type: "int", nullable: true),
                    EDFID7 = table.Column<int>(type: "int", nullable: true),
                    EDFID8 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__8Ds", x => x.ID);
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID0",
                        column: x => x.EDFID0,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID1",
                        column: x => x.EDFID1,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID2",
                        column: x => x.EDFID2,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID3",
                        column: x => x.EDFID3,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID4",
                        column: x => x.EDFID4,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID5",
                        column: x => x.EDFID5,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID6",
                        column: x => x.EDFID6,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID7",
                        column: x => x.EDFID7,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID8",
                        column: x => x.EDFID8,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PIR_PlanID",
                table: "PIR",
                column: "PlanID");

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
                name: "FK_FileUpload_PIR_PIRID",
                table: "FileUpload",
                column: "PIRID",
                principalTable: "PIR",
                principalColumn: "PIRID");

            migrationBuilder.AddForeignKey(
                name: "FK_PIR__8Ds_PlanID",
                table: "PIR",
                column: "PlanID",
                principalTable: "_8Ds",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileUpload_PIR_PIRID",
                table: "FileUpload");

            migrationBuilder.DropForeignKey(
                name: "FK_PIR__8Ds_PlanID",
                table: "PIR");

            migrationBuilder.DropTable(
                name: "_8Ds");

            migrationBuilder.DropTable(
                name: "_8DFiles");

            migrationBuilder.DropIndex(
                name: "IX_PIR_PlanID",
                table: "PIR");

            migrationBuilder.DropColumn(
                name: "PlanID",
                table: "PIR");

            migrationBuilder.RenameColumn(
                name: "PIRID",
                table: "FileUpload",
                newName: "PirId");

            migrationBuilder.RenameIndex(
                name: "IX_FileUpload_PIRID",
                table: "FileUpload",
                newName: "IX_FileUpload_PirId");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_PIR_PirId",
                table: "FileUpload",
                column: "PirId",
                principalTable: "PIR",
                principalColumn: "PIRID");
        }
    }
}
