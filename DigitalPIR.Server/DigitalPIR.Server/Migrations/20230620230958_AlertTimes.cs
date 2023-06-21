using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class AlertTimes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AlertTimeLimits",
                columns: table => new
                {
                    AlerTimeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Concept = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OnTime = table.Column<int>(type: "int", nullable: true),
                    Overdue = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertTimeLimits", x => x.AlerTimeID);
                });

            migrationBuilder.InsertData(
                table: "AlertTimeLimits",
                columns: new[] { "AlerTimeID", "Concept", "OnTime", "Overdue" },
                values: new object[,]
                {
                    { 1, "PIR Creation/Correction", 12, 12 },
                    { 2, "PIR Review", 24, 48 },
                    { 3, "Local Supplier PIR Response", 24, 24 },
                    { 4, "Overseas Supplier PIR Response", 24, 48 },
                    { 5, "PIR 1st Reminder Response", 24, 24 },
                    { 6, "PIR 2nd Reminder Response", 24, 24 },
                    { 7, "PS Documentation", 24, 24 },
                    { 8, "CDCP Documentation", 24, 48 },
                    { 9, "CDCP Documentation", 24, 48 },
                    { 10, "Prepare Parts For Shipping", 12, 24 },
                    { 11, "Prepare Shipping Documentation", 12, 24 },
                    { 12, "Schedule Transport", 12, 24 },
                    { 13, "PIR Aceptance of rejection from supplier", 12, 24 },
                    { 14, "PIR Dispute", 168, 168 },
                    { 15, "8D Complete", 960, 960 },
                    { 16, "Return By Truck", 168, 168 },
                    { 17, "Pick Up By Supplier", 144, 144 },
                    { 18, "Return By Shipping Account", 240, 240 },
                    { 19, "Return By Container", 1440, 1440 },
                    { 20, "Scrap At COMPAS", 144, 144 },
                    { 21, "Return By Dollies", 168, 168 },
                    { 22, "By Airfreight", 504, 504 },
                    { 23, "PIR Acceptance", 960, 960 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AlertTimeLimits");
        }
    }
}
