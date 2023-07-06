using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class nullables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NGTickets_FileUpload_File4MFileUploadId",
                table: "NGTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_NGTickets_ResourceUris_EvidenceId",
                table: "NGTickets");

            migrationBuilder.AlterColumn<string>(
                name: "Part",
                table: "NGTickets",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "NGTickets",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<DateTime>(
                name: "JudgeDate",
                table: "NGTickets",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<int>(
                name: "File4MFileUploadId",
                table: "NGTickets",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "EvidenceId",
                table: "NGTickets",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_FileUpload_File4MFileUploadId",
                table: "NGTickets",
                column: "File4MFileUploadId",
                principalTable: "FileUpload",
                principalColumn: "FileUploadId");

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_ResourceUris_EvidenceId",
                table: "NGTickets",
                column: "EvidenceId",
                principalTable: "ResourceUris",
                principalColumn: "Id");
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

            migrationBuilder.AlterColumn<string>(
                name: "Part",
                table: "NGTickets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Model",
                table: "NGTickets",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "JudgeDate",
                table: "NGTickets",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "File4MFileUploadId",
                table: "NGTickets",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EvidenceId",
                table: "NGTickets",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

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
    }
}
