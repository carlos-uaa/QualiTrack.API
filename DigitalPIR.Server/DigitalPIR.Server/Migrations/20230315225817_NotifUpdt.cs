using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class NotifUpdt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_PartsMaster_PartID",
                table: "Notifications");

            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Users_StaffUserID",
                table: "Notifications");

            migrationBuilder.DropIndex(
                name: "IX_Notifications_PartID",
                table: "Notifications");

            migrationBuilder.RenameColumn(
                name: "PartID",
                table: "Notifications",
                newName: "TargetRelation");

            migrationBuilder.AlterColumn<int>(
                name: "StaffUserID",
                table: "Notifications",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "NotificationType",
                table: "Notifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_StaffUserID",
                table: "Notifications",
                column: "StaffUserID",
                principalTable: "Users",
                principalColumn: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notifications_Users_StaffUserID",
                table: "Notifications");

            migrationBuilder.DropColumn(
                name: "NotificationType",
                table: "Notifications");

            migrationBuilder.RenameColumn(
                name: "TargetRelation",
                table: "Notifications",
                newName: "PartID");

            migrationBuilder.AlterColumn<int>(
                name: "StaffUserID",
                table: "Notifications",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_PartID",
                table: "Notifications",
                column: "PartID");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_PartsMaster_PartID",
                table: "Notifications",
                column: "PartID",
                principalTable: "PartsMaster",
                principalColumn: "PartID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_StaffUserID",
                table: "Notifications",
                column: "StaffUserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
