using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class PirFolloup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PIR_EditionHistories");

            migrationBuilder.AddColumn<int>(
                name: "FollowUpStatus",
                table: "PIR",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "QuantityToCharge",
                table: "PIR",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PIR_ActionHistories",
                columns: table => new
                {
                    HistoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PIRID = table.Column<int>(type: "int", nullable: false),
                    EditedByUserID = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PIR_ActionHistories", x => x.HistoryID);
                    table.ForeignKey(
                        name: "FK_PIR_ActionHistories_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PIR_ActionHistories_Users_EditedByUserID",
                        column: x => x.EditedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_PIR_ActionHistories_EditedByUserID",
                table: "PIR_ActionHistories",
                column: "EditedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_ActionHistories_PIRID",
                table: "PIR_ActionHistories",
                column: "PIRID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PIR_ActionHistories");

            migrationBuilder.DropColumn(
                name: "FollowUpStatus",
                table: "PIR");

            migrationBuilder.DropColumn(
                name: "QuantityToCharge",
                table: "PIR");

            migrationBuilder.CreateTable(
                name: "PIR_EditionHistories",
                columns: table => new
                {
                    HistoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EditedByUserID = table.Column<int>(type: "int", nullable: false),
                    PIRID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PIR_EditionHistories", x => x.HistoryID);
                    table.ForeignKey(
                        name: "FK_PIR_EditionHistories_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PIR_EditionHistories_Users_EditedByUserID",
                        column: x => x.EditedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PIR_EditionHistories_EditedByUserID",
                table: "PIR_EditionHistories",
                column: "EditedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_EditionHistories_PIRID",
                table: "PIR_EditionHistories",
                column: "PIRID");
        }
    }
}
