using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class AlertsLogicDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AlerTimeID",
                table: "AlertTimeLimits",
                newName: "AlertTimeID");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "AlertTimeLimits",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 1,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 2,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 3,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 4,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 5,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 6,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 7,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 8,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 9,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 10,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 11,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 12,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 13,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 14,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 15,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 16,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 17,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 18,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 19,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 20,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 21,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 22,
                column: "IsActive",
                value: true);

            migrationBuilder.UpdateData(
                table: "AlertTimeLimits",
                keyColumn: "AlertTimeID",
                keyValue: 23,
                column: "IsActive",
                value: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "AlertTimeLimits");

            migrationBuilder.RenameColumn(
                name: "AlertTimeID",
                table: "AlertTimeLimits",
                newName: "AlerTimeID");
        }
    }
}
