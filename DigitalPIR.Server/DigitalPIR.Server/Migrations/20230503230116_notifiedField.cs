using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class notifiedField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "OutOfLimitNotified",
                table: "PIR",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OutOfLimitNotified",
                table: "PIR");
        }
    }
}
