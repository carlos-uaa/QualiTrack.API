using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DigitalPIR.Server.Migrations
{
    /// <inheritdoc />
    public partial class Renew : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "_8DFiles",
                columns: table => new
                {
                    EDFID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__8DFiles", x => x.EDFID);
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
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DefectsCategories", x => x.DefectID);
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
                name: "Suppliers",
                columns: table => new
                {
                    SupplierID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SupplierName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suppliers", x => x.SupplierID);
                });

            migrationBuilder.CreateTable(
                name: "_8Ds",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    status = table.Column<int>(type: "int", nullable: false),
                    EDFID0 = table.Column<int>(type: "int", nullable: true),
                    EDFID1 = table.Column<int>(type: "int", nullable: true),
                    EDFID2 = table.Column<int>(type: "int", nullable: true),
                    EDFID3 = table.Column<int>(type: "int", nullable: true),
                    EDFID4 = table.Column<int>(type: "int", nullable: true),
                    EDFID5 = table.Column<int>(type: "int", nullable: true),
                    EDFID6 = table.Column<int>(type: "int", nullable: true),
                    EDFID7 = table.Column<int>(type: "int", nullable: true),
                    EDFID8 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__8Ds", x => x.ID);
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID0",
                        column: x => x.EDFID0,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID1",
                        column: x => x.EDFID1,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID2",
                        column: x => x.EDFID2,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID3",
                        column: x => x.EDFID3,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID4",
                        column: x => x.EDFID4,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID5",
                        column: x => x.EDFID5,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID6",
                        column: x => x.EDFID6,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID7",
                        column: x => x.EDFID7,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
                    table.ForeignKey(
                        name: "FK__8Ds__8DFiles_EDFID8",
                        column: x => x.EDFID8,
                        principalTable: "_8DFiles",
                        principalColumn: "EDFID");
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
                name: "UserTypes",
                columns: table => new
                {
                    UserTypeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PirPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    PartPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    AreasPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    CompaniesPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    ContactsPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    DefectsPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    NGMatPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    ModelsPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    PlantsPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    SupplierPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    UsersPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    UserTypesPermitsPermitID = table.Column<int>(type: "int", nullable: true),
                    Position = table.Column<int>(type: "int", nullable: false),
                    RelationID = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTypes", x => x.UserTypeID);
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
                        name: "FK_UserTypes_Permits_ModelsPermitsPermitID",
                        column: x => x.ModelsPermitsPermitID,
                        principalTable: "Permits",
                        principalColumn: "PermitID");
                    table.ForeignKey(
                        name: "FK_UserTypes_Permits_NGMatPermitsPermitID",
                        column: x => x.NGMatPermitsPermitID,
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
                    PIRID = table.Column<int>(type: "int", nullable: true)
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
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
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
                    OutOfLimitNotified = table.Column<bool>(type: "bit", nullable: false),
                    MadeByUserID = table.Column<int>(type: "int", nullable: true),
                    StaffUserID = table.Column<int>(type: "int", nullable: true),
                    CompanyStaffUserID = table.Column<int>(type: "int", nullable: true),
                    SupplierID = table.Column<int>(type: "int", nullable: true),
                    TotalTallyInspected = table.Column<int>(name: "TotalTally_Inspected", type: "int", nullable: true),
                    TotalTallyReworkedScraped = table.Column<int>(name: "TotalTally_Reworked_Scraped", type: "int", nullable: true),
                    TotalTallyRejected = table.Column<int>(name: "TotalTally_Rejected", type: "int", nullable: true),
                    TotalTallyAccepted = table.Column<int>(name: "TotalTally_Accepted", type: "int", nullable: true),
                    InspectionTime = table.Column<int>(type: "int", nullable: false),
                    ReworkTime = table.Column<int>(type: "int", nullable: false),
                    ProductionShutdown = table.Column<int>(type: "int", nullable: false),
                    AdministrativeCharge = table.Column<int>(type: "int", nullable: false),
                    QuantityToCharge = table.Column<int>(type: "int", nullable: true),
                    FollowUpStatus = table.Column<int>(type: "int", nullable: false),
                    CategoryDefectID = table.Column<int>(type: "int", nullable: true),
                    DefectDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Area = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ScrapAt = table.Column<int>(type: "int", nullable: true),
                    Judgement = table.Column<int>(type: "int", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    PlanID = table.Column<int>(type: "int", nullable: true)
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
                name: "ResourceUris",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Uri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    type = table.Column<string>(type: "nvarchar(max)", nullable: false),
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
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserTypeID = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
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

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID0",
                table: "_8Ds",
                column: "EDFID0");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID1",
                table: "_8Ds",
                column: "EDFID1");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID2",
                table: "_8Ds",
                column: "EDFID2");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID3",
                table: "_8Ds",
                column: "EDFID3");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID4",
                table: "_8Ds",
                column: "EDFID4");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID5",
                table: "_8Ds",
                column: "EDFID5");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID6",
                table: "_8Ds",
                column: "EDFID6");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID7",
                table: "_8Ds",
                column: "EDFID7");

            migrationBuilder.CreateIndex(
                name: "IX__8Ds_EDFID8",
                table: "_8Ds",
                column: "EDFID8");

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
                name: "IX_FileUpload_FaultyPartId",
                table: "FileUpload",
                column: "FaultyPartId");

            migrationBuilder.CreateIndex(
                name: "IX_FileUpload_PIRID",
                table: "FileUpload",
                column: "PIRID");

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
                name: "IX_PIR_ActionHistories_EditedByUserID",
                table: "PIR_ActionHistories",
                column: "EditedByUserID");

            migrationBuilder.CreateIndex(
                name: "IX_PIR_ActionHistories_PIRID",
                table: "PIR_ActionHistories",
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
                name: "IX_Users_PIRID",
                table: "Users",
                column: "PIRID");

            migrationBuilder.CreateIndex(
                name: "IX_Users_UserTypeID",
                table: "Users",
                column: "UserTypeID");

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
                name: "IX_UserTypes_ModelsPermitsPermitID",
                table: "UserTypes",
                column: "ModelsPermitsPermitID");

            migrationBuilder.CreateIndex(
                name: "IX_UserTypes_NGMatPermitsPermitID",
                table: "UserTypes",
                column: "NGMatPermitsPermitID");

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
                name: "FK_FileUpload_PIR_PIRID",
                table: "FileUpload",
                column: "PIRID",
                principalTable: "PIR",
                principalColumn: "PIRID");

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID0",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID1",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID2",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID3",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID4",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID5",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID6",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID7",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK__8Ds__8DFiles_EDFID8",
                table: "_8Ds");

            migrationBuilder.DropForeignKey(
                name: "FK_Companies_CompanyDataFlags_FlagsDataFlagsSetID",
                table: "Companies");

            migrationBuilder.DropForeignKey(
                name: "FK_PIR_Suppliers_SupplierID",
                table: "PIR");

            migrationBuilder.DropForeignKey(
                name: "FK_PIR_Users_CompanyStaffUserID",
                table: "PIR");

            migrationBuilder.DropForeignKey(
                name: "FK_PIR_Users_MadeByUserID",
                table: "PIR");

            migrationBuilder.DropForeignKey(
                name: "FK_PIR_Users_StaffUserID",
                table: "PIR");

            migrationBuilder.DropTable(
                name: "Areas");

            migrationBuilder.DropTable(
                name: "ContactsRelations");

            migrationBuilder.DropTable(
                name: "FileUpload");

            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "OverseasSupplierInformation");

            migrationBuilder.DropTable(
                name: "PIR_ActionHistories");

            migrationBuilder.DropTable(
                name: "ResourceUris");

            migrationBuilder.DropTable(
                name: "ReviewedParts");

            migrationBuilder.DropTable(
                name: "ContactGroups");

            migrationBuilder.DropTable(
                name: "FaultyParts");

            migrationBuilder.DropTable(
                name: "PartsMaster");

            migrationBuilder.DropTable(
                name: "Plants");

            migrationBuilder.DropTable(
                name: "_8DFiles");

            migrationBuilder.DropTable(
                name: "CompanyDataFlags");

            migrationBuilder.DropTable(
                name: "Suppliers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "PIR");

            migrationBuilder.DropTable(
                name: "UserTypes");

            migrationBuilder.DropTable(
                name: "DefectsCategories");

            migrationBuilder.DropTable(
                name: "VehicleModels");

            migrationBuilder.DropTable(
                name: "_8Ds");

            migrationBuilder.DropTable(
                name: "Permits");

            migrationBuilder.DropTable(
                name: "Companies");
        }
    }
}
