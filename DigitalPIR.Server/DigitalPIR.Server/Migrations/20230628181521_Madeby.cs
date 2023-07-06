using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class Madeby : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NGTickets_Users_ToUserID",
                table: "NGTickets");

            migrationBuilder.AlterColumn<int>(
                name: "ToUserID",
                table: "NGTickets",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "MadeByUserID",
                table: "NGTickets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NGTickets_MadeByUserID",
                table: "NGTickets",
                column: "MadeByUserID");

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_Users_MadeByUserID",
                table: "NGTickets",
                column: "MadeByUserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_Users_ToUserID",
                table: "NGTickets",
                column: "ToUserID",
                principalTable: "Users",
                principalColumn: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NGTickets_Users_MadeByUserID",
                table: "NGTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_NGTickets_Users_ToUserID",
                table: "NGTickets");

            migrationBuilder.DropIndex(
                name: "IX_NGTickets_MadeByUserID",
                table: "NGTickets");

            migrationBuilder.DropColumn(
                name: "MadeByUserID",
                table: "NGTickets");

            migrationBuilder.AlterColumn<int>(
                name: "ToUserID",
                table: "NGTickets",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_Users_ToUserID",
                table: "NGTickets",
                column: "ToUserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
