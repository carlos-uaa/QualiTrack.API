using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class historyGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PIRID",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_PIRID",
                table: "Users",
                column: "PIRID");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_PIR_PIRID",
                table: "Users",
                column: "PIRID",
                principalTable: "PIR",
                principalColumn: "PIRID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_PIR_PIRID",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_PIRID",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PIRID",
                table: "Users");
        }
    }
}
