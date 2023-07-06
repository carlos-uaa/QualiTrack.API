using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class Changes2NGT : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUris_NGTickets_NGTicketTicketID",
                table: "ResourceUris");

            migrationBuilder.DropIndex(
                name: "IX_ResourceUris_NGTicketTicketID",
                table: "ResourceUris");

            migrationBuilder.DropColumn(
                name: "NGTicketTicketID",
                table: "ResourceUris");

            migrationBuilder.AddColumn<int>(
                name: "EvidenceId",
                table: "NGTickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "File4MFileUploadId",
                table: "NGTickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "NGTickets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_NGTickets_EvidenceId",
                table: "NGTickets",
                column: "EvidenceId");

            migrationBuilder.CreateIndex(
                name: "IX_NGTickets_File4MFileUploadId",
                table: "NGTickets",
                column: "File4MFileUploadId");

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_FileUpload_File4MFileUploadId",
                table: "NGTickets",
                column: "File4MFileUploadId",
                principalTable: "FileUpload",
                principalColumn: "FileUploadId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_ResourceUris_EvidenceId",
                table: "NGTickets",
                column: "EvidenceId",
                principalTable: "ResourceUris",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NGTickets_FileUpload_File4MFileUploadId",
                table: "NGTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_NGTickets_ResourceUris_EvidenceId",
                table: "NGTickets");

            migrationBuilder.DropIndex(
                name: "IX_NGTickets_EvidenceId",
                table: "NGTickets");

            migrationBuilder.DropIndex(
                name: "IX_NGTickets_File4MFileUploadId",
                table: "NGTickets");

            migrationBuilder.DropColumn(
                name: "EvidenceId",
                table: "NGTickets");

            migrationBuilder.DropColumn(
                name: "File4MFileUploadId",
                table: "NGTickets");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "NGTickets");

            migrationBuilder.AddColumn<int>(
                name: "NGTicketTicketID",
                table: "ResourceUris",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResourceUris_NGTicketTicketID",
                table: "ResourceUris",
                column: "NGTicketTicketID");

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceUris_NGTickets_NGTicketTicketID",
                table: "ResourceUris",
                column: "NGTicketTicketID",
                principalTable: "NGTickets",
                principalColumn: "TicketID");
        }
    }
}
