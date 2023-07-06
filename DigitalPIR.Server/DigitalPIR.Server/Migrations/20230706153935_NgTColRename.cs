using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class NgTColRename : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserTypes_Permits_NGMatPermitsPermitID",
                table: "UserTypes");

            migrationBuilder.RenameColumn(
                name: "NGMatPermitsPermitID",
                table: "UserTypes",
                newName: "NgTicketsPermitsPermitID");

            migrationBuilder.RenameIndex(
                name: "IX_UserTypes_NGMatPermitsPermitID",
                table: "UserTypes",
                newName: "IX_UserTypes_NgTicketsPermitsPermitID");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTypes_Permits_NgTicketsPermitsPermitID",
                table: "UserTypes",
                column: "NgTicketsPermitsPermitID",
                principalTable: "Permits",
                principalColumn: "PermitID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserTypes_Permits_NgTicketsPermitsPermitID",
                table: "UserTypes");

            migrationBuilder.RenameColumn(
                name: "NgTicketsPermitsPermitID",
                table: "UserTypes",
                newName: "NGMatPermitsPermitID");

            migrationBuilder.RenameIndex(
                name: "IX_UserTypes_NgTicketsPermitsPermitID",
                table: "UserTypes",
                newName: "IX_UserTypes_NGMatPermitsPermitID");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTypes_Permits_NGMatPermitsPermitID",
                table: "UserTypes",
                column: "NGMatPermitsPermitID",
                principalTable: "Permits",
                principalColumn: "PermitID");
        }
    }
}
