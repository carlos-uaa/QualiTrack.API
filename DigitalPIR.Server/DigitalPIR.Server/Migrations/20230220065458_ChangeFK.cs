using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class ChangeFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CompanyDataFlags",
                columns: table => new
                {
                    DataFlagsSetID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsesAditionalPartNumber = table.Column<bool>(type: "bit", nullable: false),
                    UsesShop = table.Column<bool>(type: "bit", nullable: false),
                    UsesCompanyStaff = table.Column<bool>(type: "bit", nullable: false),
                    UsesTRIM = table.Column<bool>(type: "bit", nullable: false),
                    UsesPIRExtraOptions = table.Column<bool>(type: "bit", nullable: false),
                    UsesReviewdPartsOrder = table.Column<bool>(type: "bit", nullable: false),
                    ShowsAdministrativeCharge = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyDataFlags", x => x.DataFlagsSetID);
                });

            migrationBuilder.CreateTable(
                name: "DefectsCategories",
                columns: table => new
                {
                    DefectID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefectsCategories", x => x.DefectID);
                });

            migrationBuilder.CreateTable(
                name: "Plants",
                columns: table => new
                {
                    PlantID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Plants", x => x.PlantID);
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    SupplierID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.SupplierID);
                });

            migrationBuilder.CreateTable(
                name: "UserTypes",
                columns: table => new
                {
                    UserTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTypes", x => x.UserTypeID);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    CompanyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    FlagsDataFlagsSetID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.CompanyID);
                    table.ForeignKey(
                        name: "FK_Companies_CompanyDataFlags_FlagsDataFlagsSetID",
                        column: x => x.FlagsDataFlagsSetID,
                        principalTable: "CompanyDataFlags",
                        principalColumn: "DataFlagsSetID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContactGroups",
                columns: table => new
                {
                    ContactGroupId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SupplierID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactGroups", x => x.ContactGroupId);
                    table.ForeignKey(
                        name: "FK_ContactGroups_Suppliers_SupplierID",
                        column: x => x.SupplierID,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserPrincipalName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserTypeID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_Users_UserTypes_UserTypeID",
                        column: x => x.UserTypeID,
                        principalTable: "UserTypes",
                        principalColumn: "UserTypeID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "VehicleModels",
                columns: table => new
                {
                    ModelID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CompanyID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VehicleModels", x => x.ModelID);
                    table.ForeignKey(
                        name: "FK_VehicleModels_Companies_CompanyID",
                        column: x => x.CompanyID,
                        principalTable: "Companies",
                        principalColumn: "CompanyID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ContactsRelations",
                columns: table => new
                {
                    ContactGroupId = table.Column<int>(type: "int", nullable: false),
                    ContactsUserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactsRelations", x => new { x.ContactGroupId, x.ContactsUserID });
                    table.ForeignKey(
                        name: "FK_ContactsRelations_ContactGroups_ContactGroupId",
                        column: x => x.ContactGroupId,
                        principalTable: "ContactGroups",
                        principalColumn: "ContactGroupId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContactsRelations_Users_ContactsUserID",
                        column: x => x.ContactsUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PIR",
                columns: table => new
                {
                    PIRID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControlNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PreviousPIR = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MadeByUserID = table.Column<int>(type: "int", nullable: true),
                    StaffUserID = table.Column<int>(type: "int", nullable: true),
                    CompanyStaffUserID = table.Column<int>(type: "int", nullable: true),
                    SupplierID = table.Column<int>(type: "int", nullable: true),
                    TotalTallyInspected = table.Column<int>(name: "TotalTally_Inspected", type: "int", nullable: false),
                    TotalTallyReworkedScraped = table.Column<int>(name: "TotalTally_Reworked_Scraped", type: "int", nullable: false),
                    TotalTallyRejected = table.Column<int>(name: "TotalTally_Rejected", type: "int", nullable: false),
                    TotalTallyAccepted = table.Column<int>(name: "TotalTally_Accepted", type: "int", nullable: false),
                    InspectionTime = table.Column<int>(type: "int", nullable: false),
                    ReworkTime = table.Column<int>(type: "int", nullable: false),
                    ProductionShutdown = table.Column<int>(type: "int", nullable: false),
                    AdministrativeCharge = table.Column<int>(type: "int", nullable: false),
                    CategoryDefectID = table.Column<int>(type: "int", nullable: true),
                    DefectDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Area = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ScrapAt = table.Column<int>(type: "int", nullable: false),
                    PIRStatus = table.Column<int>(name: "PIR_Status", type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PIR", x => x.PIRID);
                    table.ForeignKey(
                        name: "FK_PIR_DefectsCategories_CategoryDefectID",
                        column: x => x.CategoryDefectID,
                        principalTable: "DefectsCategories",
                        principalColumn: "DefectID");
                    table.ForeignKey(
                        name: "FK_PIR_Suppliers_SupplierID",
                        column: x => x.SupplierID,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierID");
                    table.ForeignKey(
                        name: "FK_PIR_Users_CompanyStaffUserID",
                        column: x => x.CompanyStaffUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_PIR_Users_MadeByUserID",
                        column: x => x.MadeByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_PIR_Users_StaffUserID",
                        column: x => x.StaffUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "PartsMaster",
                columns: table => new
                {
                    PartID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyID = table.Column<int>(type: "int", nullable: false),
                    PartNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AditionalPartNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ModelID = table.Column<int>(type: "int", nullable: true),
                    CompasStaffUserID = table.Column<int>(type: "int", nullable: false),
                    MotherCompanyStaffUserID = table.Column<int>(type: "int", nullable: false),
                    PartDescription = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SupplierInfoSupplierID = table.Column<int>(type: "int", nullable: false),
                    PlantID = table.Column<int>(type: "int", nullable: false),
                    Shop = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartsMaster", x => x.PartID);
                    table.ForeignKey(
                        name: "FK_PartsMaster_Companies_CompanyID",
                        column: x => x.CompanyID,
                        principalTable: "Companies",
                        principalColumn: "CompanyID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PartsMaster_Plants_PlantID",
                        column: x => x.PlantID,
                        principalTable: "Plants",
                        principalColumn: "PlantID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PartsMaster_Suppliers_SupplierInfoSupplierID",
                        column: x => x.SupplierInfoSupplierID,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PartsMaster_Users_CompasStaffUserID",
                        column: x => x.CompasStaffUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_PartsMaster_Users_MotherCompanyStaffUserID",
                        column: x => x.MotherCompanyStaffUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                    table.ForeignKey(
                        name: "FK_PartsMaster_VehicleModels_ModelID",
                        column: x => x.ModelID,
                        principalTable: "VehicleModels",
                        principalColumn: "ModelID");
                });

            migrationBuilder.CreateTable(
                name: "OverseasSupplierInformation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PIRID = table.Column<int>(type: "int", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TaxID = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FedexAccount = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameOfResponsible = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PackInstructions = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OverseasSupplierInformation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OverseasSupplierInformation_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PIR_EditionHistories",
                columns: table => new
                {
                    HistoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PIRID = table.Column<int>(type: "int", nullable: false),
                    EditedByUserID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PIR_EditionHistories", x => x.HistoryID);
                    table.ForeignKey(
                        name: "FK_PIR_EditionHistories_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PIR_EditionHistories_Users_EditedByUserID",
                        column: x => x.EditedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ResourceUris",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Uri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PIRID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResourceUris", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResourceUris_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FaultyParts",
                columns: table => new
                {
                    FaultyPartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PIRID = table.Column<int>(type: "int", nullable: false),
                    PartID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    AnalysisResponsable = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StaffUserID = table.Column<int>(type: "int", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Group = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FaultyParts", x => x.FaultyPartId);
                    table.ForeignKey(
                        name: "FK_FaultyParts_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FaultyParts_PartsMaster_PartID",
                        column: x => x.PartID,
                        principalTable: "PartsMaster",
                        principalColumn: "PartID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FaultyParts_Users_StaffUserID",
                        column: x => x.StaffUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MadeBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PartID = table.Column<int>(type: "int", nullable: false),
                    StaffUserID = table.Column<int>(type: "int", nullable: false),
                    IsAccepted = table.Column<bool>(type: "bit", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationID);
                    table.ForeignKey(
                        name: "FK_Notifications_PartsMaster_PartID",
                        column: x => x.PartID,
                        principalTable: "PartsMaster",
                        principalColumn: "PartID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Notifications_Users_StaffUserID",
                        column: x => x.StaffUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReviewedParts",
                columns: table => new
                {
                    ReviewdPartID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartInfoPartID = table.Column<int>(type: "int", nullable: false),
                    PDSNRANVIN = table.Column<string>(name: "PDSN_RAN_VIN", type: "nvarchar(max)", nullable: true),
                    VINTRIM = table.Column<string>(name: "VIN_TRIM", type: "nvarchar(max)", nullable: true),
                    Order = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TallyInspected = table.Column<int>(name: "Tally_Inspected", type: "int", nullable: false),
                    TallyReworkedScraped = table.Column<int>(name: "Tally_Reworked_Scraped", type: "int", nullable: false),
                    TallyRejected = table.Column<int>(name: "Tally_Rejected", type: "int", nullable: false),
                    TallyAccepted = table.Column<int>(name: "Tally_Accepted", type: "int", nullable: false),
                    PIRID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewedParts", x => x.ReviewdPartID);
                    table.ForeignKey(
                        name: "FK_ReviewedParts_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReviewedParts_PartsMaster_PartInfoPartID",
                        column: x => x.PartInfoPartID,
                        principalTable: "PartsMaster",
                        principalColumn: "PartID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Companies_FlagsDataFlagsSetID",
                table: "Companies",
                column: "FlagsDataFlagsSetID");

            migrationBuilder.CreateIndex(
                name: "IX_ContactGroups_SupplierID",
                table: "ContactGroups",
                column: "SupplierID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactsRelations_ContactsUserID",
                table: "ContactsRelations",
                column: "ContactsUserID");

            migrationBuilder.CreateIndex(
                name: "IX_FaultyParts_PartID",
                table: "FaultyParts",
                column: "PartID");

            migrationBuilder.CreateIndex(
                name: "IX_FaultyParts_PIRID",
                table: "FaultyParts",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_FaultyParts_StaffUserID",
                table: "FaultyParts",
                column: "StaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_PartID",
                table: "Notifications",
                column: "PartID");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_StaffUserID",
                table: "Notifications",
                column: "StaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_OverseasSupplierInformation_PIRID",
                table: "OverseasSupplierInformation",
                column: "PIRID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_CompanyID",
                table: "PartsMaster",
                column: "CompanyID");

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_CompasStaffUserID",
                table: "PartsMaster",
                column: "CompasStaffUserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_ModelID",
                table: "PartsMaster",
                column: "ModelID");

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_MotherCompanyStaffUserID",
                table: "PartsMaster",
                column: "MotherCompanyStaffUserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_PlantID",
                table: "PartsMaster",
                column: "PlantID");

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_SupplierInfoSupplierID",
                table: "PartsMaster",
                column: "SupplierInfoSupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_CategoryDefectID",
                table: "PIR",
                column: "CategoryDefectID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_CompanyStaffUserID",
                table: "PIR",
                column: "CompanyStaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_MadeByUserID",
                table: "PIR",
                column: "MadeByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_StaffUserID",
                table: "PIR",
                column: "StaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_SupplierID",
                table: "PIR",
                column: "SupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_EditionHistories_EditedByUserID",
                table: "PIR_EditionHistories",
                column: "EditedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_EditionHistories_PIRID",
                table: "PIR_EditionHistories",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_ResourceUris_PIRID",
                table: "ResourceUris",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewedParts_PartInfoPartID",
                table: "ReviewedParts",
                column: "PartInfoPartID");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewedParts_PIRID",
                table: "ReviewedParts",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserTypeID",
                table: "Users",
                column: "UserTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_CompanyID",
                table: "VehicleModels",
                column: "CompanyID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactsRelations");

            migrationBuilder.DropTable(
                name: "FaultyParts");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "OverseasSupplierInformation");

            migrationBuilder.DropTable(
                name: "PIR_EditionHistories");

            migrationBuilder.DropTable(
                name: "ResourceUris");

            migrationBuilder.DropTable(
                name: "ReviewedParts");

            migrationBuilder.DropTable(
                name: "ContactGroups");

            migrationBuilder.DropTable(
                name: "PIR");

            migrationBuilder.DropTable(
                name: "PartsMaster");

            migrationBuilder.DropTable(
                name: "DefectsCategories");

            migrationBuilder.DropTable(
                name: "Plants");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "VehicleModels");

            migrationBuilder.DropTable(
                name: "UserTypes");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "CompanyDataFlags");
        }
    }
}
