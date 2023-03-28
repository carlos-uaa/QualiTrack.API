using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class Updates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PIR_Status",
                table: "PIR",
                newName: "Judgement");

            migrationBuilder.RenameColumn(
                name: "UsesCompanyStaff",
                table: "CompanyDataFlags",
                newName: "UsesMotherCompanyStaff");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PhoneNumber",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<int>(
                name: "CompasStaffUserID",
                table: "PartsMaster",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "PositionName",
                table: "CompanyDataFlags",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Email",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PhoneNumber",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PositionName",
                table: "CompanyDataFlags");

            migrationBuilder.RenameColumn(
                name: "Judgement",
                table: "PIR",
                newName: "PIR_Status");

            migrationBuilder.RenameColumn(
                name: "UsesMotherCompanyStaff",
                table: "CompanyDataFlags",
                newName: "UsesCompanyStaff");

            migrationBuilder.AlterColumn<int>(
                name: "CompasStaffUserID",
                table: "PartsMaster",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
