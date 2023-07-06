using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddedDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Date",
                table: "NGTickets",
                newName: "JudgeDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "MovePartsDate",
                table: "NGTickets",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MovePartsDate",
                table: "NGTickets");

            migrationBuilder.RenameColumn(
                name: "JudgeDate",
                table: "NGTickets",
                newName: "Date");
        }
    }
}
