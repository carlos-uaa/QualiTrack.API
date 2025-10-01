using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class AddAdditionalWPsToBeNotifiedToSupplier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Supplier_AdditionalWPs",
                columns: table => new
                {
                    AdditionalWPsToBeNotifiedUserID = table.Column<int>(type: "int", nullable: false),
                    SupplierID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier_AdditionalWPs", x => new { x.AdditionalWPsToBeNotifiedUserID, x.SupplierID });
                    table.ForeignKey(
                        name: "FK_Supplier_AdditionalWPs_Suppliers_SupplierID",
                        column: x => x.SupplierID,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Supplier_AdditionalWPs_Users_AdditionalWPsToBeNotifiedUserID",
                        column: x => x.AdditionalWPsToBeNotifiedUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_AdditionalWPs_SupplierID",
                table: "Supplier_AdditionalWPs",
                column: "SupplierID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Supplier_AdditionalWPs");
        }
    }
}
