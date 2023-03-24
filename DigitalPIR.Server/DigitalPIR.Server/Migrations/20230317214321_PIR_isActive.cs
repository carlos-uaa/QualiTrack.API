using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class PIRisActive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUris_PIR_PIRID",
                table: "ResourceUris");

            migrationBuilder.AlterColumn<int>(
                name: "PIRID",
                table: "ResourceUris",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<bool>(
                name: "isActive",
                table: "PIR",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceUris_PIR_PIRID",
                table: "ResourceUris",
                column: "PIRID",
                principalTable: "PIR",
                principalColumn: "PIRID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ResourceUris_PIR_PIRID",
                table: "ResourceUris");

            migrationBuilder.DropColumn(
                name: "isActive",
                table: "PIR");

            migrationBuilder.AlterColumn<int>(
                name: "PIRID",
                table: "ResourceUris",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ResourceUris_PIR_PIRID",
                table: "ResourceUris",
                column: "PIRID",
                principalTable: "PIR",
                principalColumn: "PIRID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
