using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class DigitalPIR : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AlertTimeLimits",
                columns: table => new
                {
                    AlertTimeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Concept = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OnTime = table.Column<int>(type: "int", nullable: true),
                    Overdue = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AlertTimeLimits", x => x.AlertTimeID);
                });

            migrationBuilder.CreateTable(
                name: "Areas",
                columns: table => new
                {
                    AreaID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Areas", x => x.AreaID);
                });

            migrationBuilder.CreateTable(
                name: "DefectsCategories",
                columns: table => new
                {
                    DefectID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefectsCategories", x => x.DefectID);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    GroupID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Groups", x => x.GroupID);
                });

            migrationBuilder.CreateTable(
                name: "LocalizationInformation",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PIRID = table.Column<int>(type: "int", nullable: false),
                    Floor = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shelf = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Level = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Box = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TRP = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalizationInformation", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Locations",
                columns: table => new
                {
                    LocationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locations", x => x.LocationID);
                });

            migrationBuilder.CreateTable(
                name: "OutsideContacts",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutsideContacts", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Permits",
                columns: table => new
                {
                    PermitID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    View = table.Column<bool>(type: "bit", nullable: false),
                    Create = table.Column<bool>(type: "bit", nullable: false),
                    Update = table.Column<bool>(type: "bit", nullable: false),
                    Deactivate = table.Column<bool>(type: "bit", nullable: false),
                    Delete = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permits", x => x.PermitID);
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
                name: "RevisionDates",
                columns: table => new
                {
                    RevisionDateID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RevisionNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastRevision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NextRevision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompanyID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RevisionDates", x => x.RevisionDateID);
                });

            migrationBuilder.CreateTable(
                name: "SupplierUserInfo",
                columns: table => new
                {
                    SupplierUserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SupplierUserInfo", x => x.SupplierUserID);
                });

            migrationBuilder.CreateTable(
                name: "UsersNotFound",
                columns: table => new
                {
                    UserNotFoundId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ObjectId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsersNotFound", x => x.UserNotFoundId);
                });

            migrationBuilder.CreateTable(
                name: "CompanyDataFlags",
                columns: table => new
                {
                    DataFlagsSetID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsesAditionalPartNumber = table.Column<bool>(type: "bit", nullable: false),
                    UsesShop = table.Column<bool>(type: "bit", nullable: false),
                    UsesMotherCompanyStaff = table.Column<bool>(type: "bit", nullable: false),
                    PositionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UsesTRIM = table.Column<bool>(type: "bit", nullable: false),
                    UsesPIRExtraOptions = table.Column<bool>(type: "bit", nullable: false),
                    UsesReviewdPartsOrder = table.Column<bool>(type: "bit", nullable: false),
                    ShowsAdministrativeCharge = table.Column<bool>(type: "bit", nullable: false),
                    DocumentationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AlertID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CompanyDataFlags", x => x.DataFlagsSetID);
                    table.ForeignKey(
                        name: "FK_CompanyDataFlags_AlertTimeLimits_AlertID",
                        column: x => x.AlertID,
                        principalTable: "AlertTimeLimits",
                        principalColumn: "AlertTimeID",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "UserTypes",
                columns: table => new
                {
                    UserTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PirPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    _8DPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    PartPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    AreasPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    CompaniesPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    ContactsPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    DefectsPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    NgTicketsPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    ModelsPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    PlantsPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    SupplierPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    UsersPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    UserTypesPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    AlertTimePermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    LocationPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    ReportPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    GroupPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    PirExtras_CanSendToStaff = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanAnalyzeStaff = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanUpdateTally = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanAnalyzeSupplier = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanUploadPartDocumentation = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanMarkAsSendParts = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanMarkAsPirComplete = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanMarkAsEscalation = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanAnalyze8DFiles = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanReviewDocumentation = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanChangeStaff = table.Column<bool>(type: "bit", nullable: true),
                    PirExtras_CanReviewStaffRejection = table.Column<bool>(type: "bit", nullable: true),
                    PartStatusExtras_CanMarkAsPartsMovedToReciving = table.Column<bool>(type: "bit", nullable: true),
                    PartStatusExtras_CanMarkAsPartsPacked = table.Column<bool>(type: "bit", nullable: true),
                    PartStatusExtras_CanUploadFiles = table.Column<bool>(type: "bit", nullable: true),
                    PartStatusExtras_CanFillLocation = table.Column<bool>(type: "bit", nullable: true),
                    NgTicketsExtras_CanAnalyzeNgTickets = table.Column<bool>(type: "bit", nullable: true),
                    NgTicketsExtras_CanMarkAsPartsMovedToWarehouse = table.Column<bool>(type: "bit", nullable: true),
                    Directives_CanUpdateDates = table.Column<bool>(type: "bit", nullable: true),
                    WhenCanPirsBeSeen = table.Column<int>(type: "int", nullable: true),
                    Position = table.Column<int>(type: "int", nullable: false),
                    RelationID = table.Column<int>(type: "int", nullable: true),
                    isPermited = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTypes", x => x.UserTypeID);
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_AlertTimePermitsPermitID",
                        column: x => x.AlertTimePermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_AreasPermitsPermitID",
                        column: x => x.AreasPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_CompaniesPermitsPermitID",
                        column: x => x.CompaniesPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_ContactsPermitsPermitID",
                        column: x => x.ContactsPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_DefectsPermitsPermitID",
                        column: x => x.DefectsPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_GroupPermitsPermitID",
                        column: x => x.GroupPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_LocationPermitsPermitID",
                        column: x => x.LocationPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_ModelsPermitsPermitID",
                        column: x => x.ModelsPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_NgTicketsPermitsPermitID",
                        column: x => x.NgTicketsPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_PartPermitsPermitID",
                        column: x => x.PartPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_PirPermitsPermitID",
                        column: x => x.PirPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_PlantsPermitsPermitID",
                        column: x => x.PlantsPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_ReportPermitsPermitID",
                        column: x => x.ReportPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_SupplierPermitsPermitID",
                        column: x => x.SupplierPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_UserTypesPermitsPermitID",
                        column: x => x.UserTypesPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_UsersPermitsPermitID",
                        column: x => x.UsersPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits__8DPermitsPermitID",
                        column: x => x._8DPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                });

            migrationBuilder.CreateTable(
                name: "Suppliers",
                columns: table => new
                {
                    SupplierID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WindowPersonSupplierUserID = table.Column<int>(type: "int", nullable: true),
                    CostumeServiceSupplierUserID = table.Column<int>(type: "int", nullable: true),
                    ManagerSupplierUserID = table.Column<int>(type: "int", nullable: true),
                    DirectorSupplierUserID = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.SupplierID);
                    table.ForeignKey(
                        name: "FK_Suppliers_SupplierUserInfo_CostumeServiceSupplierUserID",
                        column: x => x.CostumeServiceSupplierUserID,
                        principalTable: "SupplierUserInfo",
                        principalColumn: "SupplierUserID");
                    table.ForeignKey(
                        name: "FK_Suppliers_SupplierUserInfo_DirectorSupplierUserID",
                        column: x => x.DirectorSupplierUserID,
                        principalTable: "SupplierUserInfo",
                        principalColumn: "SupplierUserID");
                    table.ForeignKey(
                        name: "FK_Suppliers_SupplierUserInfo_ManagerSupplierUserID",
                        column: x => x.ManagerSupplierUserID,
                        principalTable: "SupplierUserInfo",
                        principalColumn: "SupplierUserID");
                    table.ForeignKey(
                        name: "FK_Suppliers_SupplierUserInfo_WindowPersonSupplierUserID",
                        column: x => x.WindowPersonSupplierUserID,
                        principalTable: "SupplierUserInfo",
                        principalColumn: "SupplierUserID");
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
                name: "OutsideContactsRelations",
                columns: table => new
                {
                    ContactGroupId = table.Column<int>(type: "int", nullable: false),
                    OutsideContactsID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutsideContactsRelations", x => new { x.ContactGroupId, x.OutsideContactsID });
                    table.ForeignKey(
                        name: "FK_OutsideContactsRelations_ContactGroups_ContactGroupId",
                        column: x => x.ContactGroupId,
                        principalTable: "ContactGroups",
                        principalColumn: "ContactGroupId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OutsideContactsRelations_OutsideContacts_OutsideContactsID",
                        column: x => x.OutsideContactsID,
                        principalTable: "OutsideContacts",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "_8Ds",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    status = table.Column<int>(type: "int", nullable: false),
                    InitialUploadDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FinalUploadDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InitialFileFileUploadId = table.Column<int>(type: "int", nullable: true),
                    FinalFileFileUploadId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__8Ds", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ColateralDamages",
                columns: table => new
                {
                    ColateralDamageID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartID = table.Column<int>(type: "int", nullable: false),
                    QuantityDamaged = table.Column<int>(type: "int", nullable: false),
                    PIRID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ColateralDamages", x => x.ColateralDamageID);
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
                });

            migrationBuilder.CreateTable(
                name: "FaultyParts",
                columns: table => new
                {
                    FaultyPartId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    AreaDetected = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotifyPQA = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FaultyParts", x => x.FaultyPartId);
                });

            migrationBuilder.CreateTable(
                name: "FileUpload",
                columns: table => new
                {
                    FileUploadId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StorageFileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FaultyPartId = table.Column<int>(type: "int", nullable: true),
                    NGTicketTicketID = table.Column<int>(type: "int", nullable: true),
                    NGTicketTicketID1 = table.Column<int>(type: "int", nullable: true),
                    PIRID = table.Column<int>(type: "int", nullable: true),
                    PIRID1 = table.Column<int>(type: "int", nullable: true),
                    PIRID2 = table.Column<int>(type: "int", nullable: true),
                    PIRID3 = table.Column<int>(type: "int", nullable: true),
                    PIRID4 = table.Column<int>(type: "int", nullable: true),
                    PartStatusStatusID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileUpload", x => x.FileUploadId);
                    table.ForeignKey(
                        name: "FK_FileUpload_FaultyParts_FaultyPartId",
                        column: x => x.FaultyPartId,
                        principalTable: "FaultyParts",
                        principalColumn: "FaultyPartId");
                });

            migrationBuilder.CreateTable(
                name: "NGTickets",
                columns: table => new
                {
                    TicketID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControlNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Part = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Model = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EvidenceId = table.Column<int>(type: "int", nullable: true),
                    File4MFileUploadId = table.Column<int>(type: "int", nullable: true),
                    MadeByUserID = table.Column<int>(type: "int", nullable: true),
                    StaffUserID = table.Column<int>(type: "int", nullable: true),
                    LiderUserID = table.Column<int>(type: "int", nullable: true),
                    Judgement = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    JudgeDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MovePartsDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PIRID = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NGTickets", x => x.TicketID);
                    table.ForeignKey(
                        name: "FK_NGTickets_FileUpload_File4MFileUploadId",
                        column: x => x.File4MFileUploadId,
                        principalTable: "FileUpload",
                        principalColumn: "FileUploadId");
                });

            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    NotificationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MadeBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TargetRelation = table.Column<int>(type: "int", nullable: false),
                    NotificationType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StaffUserID = table.Column<int>(type: "int", nullable: true),
                    IsAccepted = table.Column<bool>(type: "bit", nullable: false),
                    EntryDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.NotificationID);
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
                });

            migrationBuilder.CreateTable(
                name: "PartsMaster",
                columns: table => new
                {
                    PartID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyID = table.Column<int>(type: "int", nullable: false),
                    PartNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    AditionalPartNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ModelID = table.Column<int>(type: "int", nullable: true),
                    CompasStaffUserID = table.Column<int>(type: "int", nullable: true),
                    MotherCompanyStaffUserID = table.Column<int>(type: "int", nullable: true),
                    PartDescription = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SupplierInfoSupplierID = table.Column<int>(type: "int", nullable: true),
                    PlantID = table.Column<int>(type: "int", nullable: true),
                    Shop = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SupplierStaffID = table.Column<int>(type: "int", nullable: true)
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
                        principalColumn: "PlantID");
                    table.ForeignKey(
                        name: "FK_PartsMaster_Suppliers_SupplierInfoSupplierID",
                        column: x => x.SupplierInfoSupplierID,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierID");
                    table.ForeignKey(
                        name: "FK_PartsMaster_VehicleModels_ModelID",
                        column: x => x.ModelID,
                        principalTable: "VehicleModels",
                        principalColumn: "ModelID");
                });

            migrationBuilder.CreateTable(
                name: "PartStatuses",
                columns: table => new
                {
                    StatusID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PIRID = table.Column<int>(type: "int", nullable: false),
                    ResponsibleUserID = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StatusStep = table.Column<int>(type: "int", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartStatuses", x => x.StatusID);
                });

            migrationBuilder.CreateTable(
                name: "PIR",
                columns: table => new
                {
                    PIRID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ControlNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CompanyID = table.Column<int>(type: "int", nullable: true),
                    ModelID = table.Column<int>(type: "int", nullable: true),
                    PreviousPIR = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastMoveDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LimitDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    _3rdLevelEscalationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    OutOfLimitNotified = table.Column<bool>(type: "bit", nullable: false),
                    MadeByUserID = table.Column<int>(type: "int", nullable: true),
                    StaffUserID = table.Column<int>(type: "int", nullable: true),
                    CompanyStaffUserID = table.Column<int>(type: "int", nullable: true),
                    SupplierStaffUserID = table.Column<int>(type: "int", nullable: true),
                    SupplierID = table.Column<int>(type: "int", nullable: true),
                    TotalTally_Inspected = table.Column<int>(type: "int", nullable: true),
                    TotalTally_Reworked_Scraped = table.Column<int>(type: "int", nullable: true),
                    TotalTally_Rejected = table.Column<int>(type: "int", nullable: true),
                    TotalTally_Accepted = table.Column<int>(type: "int", nullable: true),
                    InspectionTime = table.Column<int>(type: "int", nullable: false),
                    ReworkTime = table.Column<int>(type: "int", nullable: false),
                    ProductionShutdown = table.Column<int>(type: "int", nullable: false),
                    AdministrativeCharge = table.Column<int>(type: "int", nullable: false),
                    QuantityToCharge = table.Column<int>(type: "int", nullable: true),
                    FollowUpStatus = table.Column<int>(type: "int", nullable: false),
                    CloseType = table.Column<int>(type: "int", nullable: false),
                    CategoryDefectID = table.Column<int>(type: "int", nullable: true),
                    DefectDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Area = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ScrapAt = table.Column<int>(type: "int", nullable: true),
                    Judgement = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    RANWarrantyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Q3Date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PlanID = table.Column<int>(type: "int", nullable: true),
                    _3rdLevelEscalation = table.Column<bool>(type: "bit", nullable: false),
                    Transport_TransportNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Transport_ContainerNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Transport_TransportistName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LocalizationType = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PIR", x => x.PIRID);
                    table.ForeignKey(
                        name: "FK_PIR_Companies_CompanyID",
                        column: x => x.CompanyID,
                        principalTable: "Companies",
                        principalColumn: "CompanyID",
                        onDelete: ReferentialAction.Restrict);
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
                        name: "FK_PIR_VehicleModels_ModelID",
                        column: x => x.ModelID,
                        principalTable: "VehicleModels",
                        principalColumn: "ModelID");
                    table.ForeignKey(
                        name: "FK_PIR__8Ds_PlanID",
                        column: x => x.PlanID,
                        principalTable: "_8Ds",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "PIRFollowUpLogs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FollowUpStatus = table.Column<int>(type: "int", nullable: false),
                    InitialDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TimeStatus = table.Column<int>(type: "int", nullable: false),
                    PIRID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PIRFollowUpLogs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PIRFollowUpLogs_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID");
                });

            migrationBuilder.CreateTable(
                name: "ResourceUris",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Uri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PIRID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResourceUris", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResourceUris_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID");
                });

            migrationBuilder.CreateTable(
                name: "ReviewedParts",
                columns: table => new
                {
                    ReviewdPartID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartInfoPartID = table.Column<int>(type: "int", nullable: false),
                    PDSN_RAN_VIN_TRIM = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Order = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Tally_Inspected = table.Column<int>(type: "int", nullable: false),
                    Tally_Reworked_Scraped = table.Column<int>(type: "int", nullable: false),
                    Tally_Rejected = table.Column<int>(type: "int", nullable: false),
                    Tally_Accepted = table.Column<int>(type: "int", nullable: false),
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
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserTypeID = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    SuperirorUserID = table.Column<int>(type: "int", nullable: true),
                    PIRID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_Users_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID");
                    table.ForeignKey(
                        name: "FK_Users_UserTypes_UserTypeID",
                        column: x => x.UserTypeID,
                        principalTable: "UserTypes",
                        principalColumn: "UserTypeID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Users_Users_SuperirorUserID",
                        column: x => x.SuperirorUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "PIR_ActionHistories",
                columns: table => new
                {
                    HistoryID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PIRID = table.Column<int>(type: "int", nullable: false),
                    EditedByUserID = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: false),
                    ActionType = table.Column<int>(type: "int", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PIR_ActionHistories", x => x.HistoryID);
                    table.ForeignKey(
                        name: "FK_PIR_ActionHistories_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PIR_ActionHistories_Users_EditedByUserID",
                        column: x => x.EditedByUserID,
                        principalTable: "Users",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "RelationUsersUsersTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<int>(type: "int", nullable: false),
                    UserTypeID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RelationUsersUsersTypes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RelationUsersUsersTypes_UserTypes_UserTypeID",
                        column: x => x.UserTypeID,
                        principalTable: "UserTypes",
                        principalColumn: "UserTypeID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RelationUsersUsersTypes_Users_UserID",
                        column: x => x.UserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SortReports",
                columns: table => new
                {
                    ReporttID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PQAStaffUserID = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SupplierID = table.Column<int>(type: "int", nullable: false),
                    ControlNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortingMotive = table.Column<int>(type: "int", nullable: false),
                    GroupID = table.Column<int>(type: "int", nullable: true),
                    SupplierStaffName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupplierStaffPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortingCompany = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortingStaffName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SortingStaffPhone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectionReason = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    PIRID = table.Column<int>(type: "int", nullable: true),
                    NGTicketTicketID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SortReports", x => x.ReporttID);
                    table.ForeignKey(
                        name: "FK_SortReports_Groups_GroupID",
                        column: x => x.GroupID,
                        principalTable: "Groups",
                        principalColumn: "GroupID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_SortReports_NGTickets_NGTicketTicketID",
                        column: x => x.NGTicketTicketID,
                        principalTable: "NGTickets",
                        principalColumn: "TicketID");
                    table.ForeignKey(
                        name: "FK_SortReports_PIR_PIRID",
                        column: x => x.PIRID,
                        principalTable: "PIR",
                        principalColumn: "PIRID");
                    table.ForeignKey(
                        name: "FK_SortReports_Suppliers_SupplierID",
                        column: x => x.SupplierID,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SortReports_Users_PQAStaffUserID",
                        column: x => x.PQAStaffUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TicketDestinatary",
                columns: table => new
                {
                    TicketID = table.Column<int>(type: "int", nullable: false),
                    ToUserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TicketDestinatary", x => new { x.TicketID, x.ToUserID });
                    table.ForeignKey(
                        name: "FK_TicketDestinatary_NGTickets_TicketID",
                        column: x => x.TicketID,
                        principalTable: "NGTickets",
                        principalColumn: "TicketID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TicketDestinatary_Users_ToUserID",
                        column: x => x.ToUserID,
                        principalTable: "Users",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReportEntries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PartNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PartName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateRecived = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectionBegining = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectionEnding = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateDeliverd = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Repetition = table.Column<bool>(type: "bit", nullable: false),
                    InspectedMaterial = table.Column<int>(type: "int", nullable: false),
                    MaterialOk = table.Column<int>(type: "int", nullable: false),
                    MaterialNG = table.Column<int>(type: "int", nullable: false),
                    MaterialRW = table.Column<int>(type: "int", nullable: false),
                    PendingMat = table.Column<int>(type: "int", nullable: false),
                    TotalOk = table.Column<int>(type: "int", nullable: false),
                    PartDefect = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RAN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AreaDetectedAreaID = table.Column<int>(type: "int", nullable: true),
                    Inspector = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SortReportReporttID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportEntries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReportEntries_Areas_AreaDetectedAreaID",
                        column: x => x.AreaDetectedAreaID,
                        principalTable: "Areas",
                        principalColumn: "AreaID");
                    table.ForeignKey(
                        name: "FK_ReportEntries_SortReports_SortReportReporttID",
                        column: x => x.SortReportReporttID,
                        principalTable: "SortReports",
                        principalColumn: "ReporttID");
                });

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_FinalFileFileUploadId",
                table: "_8Ds",
                column: "FinalFileFileUploadId");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_InitialFileFileUploadId",
                table: "_8Ds",
                column: "InitialFileFileUploadId");

            migrationBuilder.CreateIndex(
                name: "IX_ColateralDamages_PartID",
                table: "ColateralDamages",
                column: "PartID");

            migrationBuilder.CreateIndex(
                name: "IX_ColateralDamages_PIRID",
                table: "ColateralDamages",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_Companies_FlagsDataFlagsSetID",
                table: "Companies",
                column: "FlagsDataFlagsSetID");

            migrationBuilder.CreateIndex(
                name: "IX_CompanyDataFlags_AlertID",
                table: "CompanyDataFlags",
                column: "AlertID");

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
                name: "IX_FileUpload_FaultyPartId",
                table: "FileUpload",
                column: "FaultyPartId");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_NGTicketTicketID",
                table: "FileUpload",
                column: "NGTicketTicketID");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_NGTicketTicketID1",
                table: "FileUpload",
                column: "NGTicketTicketID1");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_PartStatusStatusID",
                table: "FileUpload",
                column: "PartStatusStatusID");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_PIRID",
                table: "FileUpload",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_PIRID1",
                table: "FileUpload",
                column: "PIRID1");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_PIRID2",
                table: "FileUpload",
                column: "PIRID2");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_PIRID3",
                table: "FileUpload",
                column: "PIRID3");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_PIRID4",
                table: "FileUpload",
                column: "PIRID4");

            migrationBuilder.CreateIndex(
                name: "IX_NGTickets_EvidenceId",
                table: "NGTickets",
                column: "EvidenceId");

            migrationBuilder.CreateIndex(
                name: "IX_NGTickets_File4MFileUploadId",
                table: "NGTickets",
                column: "File4MFileUploadId");

            migrationBuilder.CreateIndex(
                name: "IX_NGTickets_LiderUserID",
                table: "NGTickets",
                column: "LiderUserID");

            migrationBuilder.CreateIndex(
                name: "IX_NGTickets_MadeByUserID",
                table: "NGTickets",
                column: "MadeByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_NGTickets_PIRID",
                table: "NGTickets",
                column: "PIRID",
                unique: true,
                filter: "[PIRID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_NGTickets_StaffUserID",
                table: "NGTickets",
                column: "StaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Notifications_StaffUserID",
                table: "Notifications",
                column: "StaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_OutsideContactsRelations_OutsideContactsID",
                table: "OutsideContactsRelations",
                column: "OutsideContactsID");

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
                column: "CompasStaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_ModelID",
                table: "PartsMaster",
                column: "ModelID");

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_MotherCompanyStaffUserID",
                table: "PartsMaster",
                column: "MotherCompanyStaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_PlantID",
                table: "PartsMaster",
                column: "PlantID");

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_SupplierInfoSupplierID",
                table: "PartsMaster",
                column: "SupplierInfoSupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_PartsMaster_SupplierStaffID",
                table: "PartsMaster",
                column: "SupplierStaffID");

            migrationBuilder.CreateIndex(
                name: "IX_PartStatuses_PIRID",
                table: "PartStatuses",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_PartStatuses_ResponsibleUserID",
                table: "PartStatuses",
                column: "ResponsibleUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_CategoryDefectID",
                table: "PIR",
                column: "CategoryDefectID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_CompanyID",
                table: "PIR",
                column: "CompanyID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_CompanyStaffUserID",
                table: "PIR",
                column: "CompanyStaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_MadeByUserID",
                table: "PIR",
                column: "MadeByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_ModelID",
                table: "PIR",
                column: "ModelID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_PlanID",
                table: "PIR",
                column: "PlanID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_StaffUserID",
                table: "PIR",
                column: "StaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_SupplierID",
                table: "PIR",
                column: "SupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_SupplierStaffUserID",
                table: "PIR",
                column: "SupplierStaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_ActionHistories_EditedByUserID",
                table: "PIR_ActionHistories",
                column: "EditedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_ActionHistories_PIRID",
                table: "PIR_ActionHistories",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_PIRFollowUpLogs_PIRID",
                table: "PIRFollowUpLogs",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_RelationUsersUsersTypes_UserID",
                table: "RelationUsersUsersTypes",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_RelationUsersUsersTypes_UserTypeID",
                table: "RelationUsersUsersTypes",
                column: "UserTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_ReportEntries_AreaDetectedAreaID",
                table: "ReportEntries",
                column: "AreaDetectedAreaID");

            migrationBuilder.CreateIndex(
                name: "IX_ReportEntries_SortReportReporttID",
                table: "ReportEntries",
                column: "SortReportReporttID");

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
                name: "IX_SortReports_GroupID",
                table: "SortReports",
                column: "GroupID");

            migrationBuilder.CreateIndex(
                name: "IX_SortReports_NGTicketTicketID",
                table: "SortReports",
                column: "NGTicketTicketID");

            migrationBuilder.CreateIndex(
                name: "IX_SortReports_PIRID",
                table: "SortReports",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_SortReports_PQAStaffUserID",
                table: "SortReports",
                column: "PQAStaffUserID");

            migrationBuilder.CreateIndex(
                name: "IX_SortReports_SupplierID",
                table: "SortReports",
                column: "SupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_CostumeServiceSupplierUserID",
                table: "Suppliers",
                column: "CostumeServiceSupplierUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_DirectorSupplierUserID",
                table: "Suppliers",
                column: "DirectorSupplierUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_ManagerSupplierUserID",
                table: "Suppliers",
                column: "ManagerSupplierUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Suppliers_WindowPersonSupplierUserID",
                table: "Suppliers",
                column: "WindowPersonSupplierUserID");

            migrationBuilder.CreateIndex(
                name: "IX_TicketDestinatary_ToUserID",
                table: "TicketDestinatary",
                column: "ToUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_PIRID",
                table: "Users",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_SuperirorUserID",
                table: "Users",
                column: "SuperirorUserID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserTypeID",
                table: "Users",
                column: "UserTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes__8DPermitsPermitID",
                table: "UserTypes",
                column: "_8DPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_AlertTimePermitsPermitID",
                table: "UserTypes",
                column: "AlertTimePermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_AreasPermitsPermitID",
                table: "UserTypes",
                column: "AreasPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_CompaniesPermitsPermitID",
                table: "UserTypes",
                column: "CompaniesPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_ContactsPermitsPermitID",
                table: "UserTypes",
                column: "ContactsPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_DefectsPermitsPermitID",
                table: "UserTypes",
                column: "DefectsPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_GroupPermitsPermitID",
                table: "UserTypes",
                column: "GroupPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_LocationPermitsPermitID",
                table: "UserTypes",
                column: "LocationPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_ModelsPermitsPermitID",
                table: "UserTypes",
                column: "ModelsPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_NgTicketsPermitsPermitID",
                table: "UserTypes",
                column: "NgTicketsPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_PartPermitsPermitID",
                table: "UserTypes",
                column: "PartPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_PirPermitsPermitID",
                table: "UserTypes",
                column: "PirPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_PlantsPermitsPermitID",
                table: "UserTypes",
                column: "PlantsPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_ReportPermitsPermitID",
                table: "UserTypes",
                column: "ReportPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_SupplierPermitsPermitID",
                table: "UserTypes",
                column: "SupplierPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_UsersPermitsPermitID",
                table: "UserTypes",
                column: "UsersPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_UserTypesPermitsPermitID",
                table: "UserTypes",
                column: "UserTypesPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_VehicleModels_CompanyID",
                table: "VehicleModels",
                column: "CompanyID");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds_FileUpload_FinalFileFileUploadId",
                table: "_8Ds",
                column: "FinalFileFileUploadId",
                principalTable: "FileUpload",
                principalColumn: "FileUploadId");

            migrationBuilder.AddForeignKey(
                name: "FK__8Ds_FileUpload_InitialFileFileUploadId",
                table: "_8Ds",
                column: "InitialFileFileUploadId",
                principalTable: "FileUpload",
                principalColumn: "FileUploadId");

            migrationBuilder.AddForeignKey(
                name: "FK_ColateralDamages_PIR_PIRID",
                table: "ColateralDamages",
                column: "PIRID",
                principalTable: "PIR",
                principalColumn: "PIRID");

            migrationBuilder.AddForeignKey(
                name: "FK_ColateralDamages_PartsMaster_PartID",
                table: "ColateralDamages",
                column: "PartID",
                principalTable: "PartsMaster",
                principalColumn: "PartID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ContactsRelations_Users_ContactsUserID",
                table: "ContactsRelations",
                column: "ContactsUserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FaultyParts_PartsMaster_PartID",
                table: "FaultyParts",
                column: "PartID",
                principalTable: "PartsMaster",
                principalColumn: "PartID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_NGTickets_NGTicketTicketID",
                table: "FileUpload",
                column: "NGTicketTicketID",
                principalTable: "NGTickets",
                principalColumn: "TicketID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_NGTickets_NGTicketTicketID1",
                table: "FileUpload",
                column: "NGTicketTicketID1",
                principalTable: "NGTickets",
                principalColumn: "TicketID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_PIR_PIRID",
                table: "FileUpload",
                column: "PIRID",
                principalTable: "PIR",
                principalColumn: "PIRID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_PIR_PIRID1",
                table: "FileUpload",
                column: "PIRID1",
                principalTable: "PIR",
                principalColumn: "PIRID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_PIR_PIRID2",
                table: "FileUpload",
                column: "PIRID2",
                principalTable: "PIR",
                principalColumn: "PIRID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_PIR_PIRID3",
                table: "FileUpload",
                column: "PIRID3",
                principalTable: "PIR",
                principalColumn: "PIRID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_PIR_PIRID4",
                table: "FileUpload",
                column: "PIRID4",
                principalTable: "PIR",
                principalColumn: "PIRID");

            migrationBuilder.AddForeignKey(
                name: "FK_FileUpload_PartStatuses_PartStatusStatusID",
                table: "FileUpload",
                column: "PartStatusStatusID",
                principalTable: "PartStatuses",
                principalColumn: "StatusID");

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_PIR_PIRID",
                table: "NGTickets",
                column: "PIRID",
                principalTable: "PIR",
                principalColumn: "PIRID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_ResourceUris_EvidenceId",
                table: "NGTickets",
                column: "EvidenceId",
                principalTable: "ResourceUris",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_Users_LiderUserID",
                table: "NGTickets",
                column: "LiderUserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_Users_MadeByUserID",
                table: "NGTickets",
                column: "MadeByUserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_NGTickets_Users_StaffUserID",
                table: "NGTickets",
                column: "StaffUserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_Notifications_Users_StaffUserID",
                table: "Notifications",
                column: "StaffUserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_OverseasSupplierInformation_PIR_PIRID",
                table: "OverseasSupplierInformation",
                column: "PIRID",
                principalTable: "PIR",
                principalColumn: "PIRID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_Users_CompasStaffUserID",
                table: "PartsMaster",
                column: "CompasStaffUserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_Users_MotherCompanyStaffUserID",
                table: "PartsMaster",
                column: "MotherCompanyStaffUserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_PartsMaster_Users_SupplierStaffID",
                table: "PartsMaster",
                column: "SupplierStaffID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_PartStatuses_PIR_PIRID",
                table: "PartStatuses",
                column: "PIRID",
                principalTable: "PIR",
                principalColumn: "PIRID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PartStatuses_Users_ResponsibleUserID",
                table: "PartStatuses",
                column: "ResponsibleUserID",
                principalTable: "Users",
                principalColumn: "UserID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_PIR_Users_CompanyStaffUserID",
                table: "PIR",
                column: "CompanyStaffUserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_PIR_Users_MadeByUserID",
                table: "PIR",
                column: "MadeByUserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_PIR_Users_StaffUserID",
                table: "PIR",
                column: "StaffUserID",
                principalTable: "Users",
                principalColumn: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_PIR_Users_SupplierStaffUserID",
                table: "PIR",
                column: "SupplierStaffUserID",
                principalTable: "Users",
                principalColumn: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__8Ds_FileUpload_FinalFileFileUploadId",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds_FileUpload_InitialFileFileUploadId",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK_NGTickets_FileUpload_File4MFileUploadId",
                table: "NGTickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_PIR_PIRID",
                table: "Users");

            migrationBuilder.DropTable(
                name: "ColateralDamages");

            migrationBuilder.DropTable(
                name: "ContactsRelations");

            migrationBuilder.DropTable(
                name: "LocalizationInformation");

            migrationBuilder.DropTable(
                name: "Locations");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "OutsideContactsRelations");

            migrationBuilder.DropTable(
                name: "OverseasSupplierInformation");

            migrationBuilder.DropTable(
                name: "PIR_ActionHistories");

            migrationBuilder.DropTable(
                name: "PIRFollowUpLogs");

            migrationBuilder.DropTable(
                name: "RelationUsersUsersTypes");

            migrationBuilder.DropTable(
                name: "ReportEntries");

            migrationBuilder.DropTable(
                name: "ReviewedParts");

            migrationBuilder.DropTable(
                name: "RevisionDates");

            migrationBuilder.DropTable(
                name: "TicketDestinatary");

            migrationBuilder.DropTable(
                name: "UsersNotFound");

            migrationBuilder.DropTable(
                name: "ContactGroups");

            migrationBuilder.DropTable(
                name: "OutsideContacts");

            migrationBuilder.DropTable(
                name: "Areas");

            migrationBuilder.DropTable(
                name: "SortReports");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "FileUpload");

            migrationBuilder.DropTable(
                name: "FaultyParts");

            migrationBuilder.DropTable(
                name: "NGTickets");

            migrationBuilder.DropTable(
                name: "PartStatuses");

            migrationBuilder.DropTable(
                name: "PartsMaster");

            migrationBuilder.DropTable(
                name: "ResourceUris");

            migrationBuilder.DropTable(
                name: "Plants");

            migrationBuilder.DropTable(
                name: "PIR");

            migrationBuilder.DropTable(
                name: "DefectsCategories");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "VehicleModels");

            migrationBuilder.DropTable(
                name: "_8Ds");

            migrationBuilder.DropTable(
                name: "SupplierUserInfo");

            migrationBuilder.DropTable(
                name: "UserTypes");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "Permits");

            migrationBuilder.DropTable(
                name: "CompanyDataFlags");

            migrationBuilder.DropTable(
                name: "AlertTimeLimits");
        }
    }
}
