using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class pir_extra_permits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PirExtras_CanDownloadPir",
                table: "UserTypes",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PirExtras_CanMarkAsScrapProcessCompleted",
                table: "UserTypes",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PirExtras_CanDownloadPir",
                table: "UserTypes");

            migrationBuilder.DropColumn(
                name: "PirExtras_CanMarkAsScrapProcessCompleted",
                table: "UserTypes");
        }
    }
}
