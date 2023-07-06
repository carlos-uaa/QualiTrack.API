using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class NGandPARTSTATUS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "UserTypeID",
                table: "Users",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "NGTicketTicketID",
                table: "ResourceUris",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NGTicketTicketID",
                table: "FileUpload",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "NGTickets",
                columns: table => new
                {
                    TicketID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Part = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToUserID = table.Column<int>(type: "int", nullable: false),
                    Judgement = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NGTickets", x => x.TicketID);
                    table.ForeignKey(
                        name: "FK_NGTickets_Users_ToUserID",
                        column: x => x.ToUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PartStatuses",
                columns: table => new
                {
                    StatusID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PIRID = table.Column<int>(type: "int", nullable: false),
                    ResponsibleUserID = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusStep = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartStatuses", x => x.StatusID);
                    table.ForeignKey(
                        name: "FK_PartStatuses_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PartStatuses_Users_ResponsibleUserID",
                        column: x => x.ResponsibleUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ResourceUris_NGTicketTicketID",
                table: "ResourceUris",
                column: "NGTicketTicketID");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_NGTicketTicketID",
                table: "FileUpload",
                column: "NGTicketTicketID");

            migrationBuilder.CreateIndex(
                name: "IX_NGTickets_ToUserID",
                table: "NGTickets",
                column: "ToUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PartStatuses_PIRID",
                table: "PartStatuses",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_PartStatuses_ResponsibleUserID",
                table: "PartStatuses",
                column: "ResponsibleUserID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_NGTickets_NGTicketTicketID",
                table: "FileUpload",
                column: "NGTicketTicketID",
                principalTable: "NGTickets",
                principalColumn: "TicketID");

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceUris_NGTickets_NGTicketTicketID",
                table: "ResourceUris",
                column: "NGTicketTicketID",
                principalTable: "NGTickets",
                principalColumn: "TicketID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_FileUpload_NGTickets_NGTicketTicketID",
                table: "FileUpload");

            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUris_NGTickets_NGTicketTicketID",
                table: "ResourceUris");

            migrationBuilder.DropTable(
                name: "NGTickets");

            migrationBuilder.DropTable(
                name: "PartStatuses");

            migrationBuilder.DropIndex(
                name: "IX_ResourceUris_NGTicketTicketID",
                table: "ResourceUris");

            migrationBuilder.DropIndex(
                name: "IX_FileUpload_NGTicketTicketID",
                table: "FileUpload");

            migrationBuilder.DropColumn(
                name: "NGTicketTicketID",
                table: "ResourceUris");

            migrationBuilder.DropColumn(
                name: "NGTicketTicketID",
                table: "FileUpload");

            migrationBuilder.AlterColumn<int>(
                name: "UserTypeID",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
