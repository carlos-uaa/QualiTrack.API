

//using AutoMapper;
//using DigitalPIR.Server.Configurations;
//using DigitalPIR.Server.Controllers;
//using DigitalPIR.Server;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.Extensions.Options;
//using Microsoft.AspNetCore.Mvc;
//using DigitalPIR.Server.DTOs;
//using DigitalPIR.Server.Models.PIR_Models;
//using Microsoft.EntityFrameworkCore;
//using System;
//using Moq;
//using DigitalPIR.Server.Models;

//namespace DigitalPirTests
//{
//    public class PirTest
//    {
//        PIRsController _controller;
//        private readonly DatabaseContext _context;
//        private readonly Mock<IMapper> _mockMapper;
//        private readonly Mock<IWebHostEnvironment> _mockEnvironment;
//        private readonly Mock<IOptions<AppSettings>> _mockAppSettings;

//        public PirTest()
//        {
//            // Configurar el contexto con una base de datos en memoria
//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestDatabase") // 👈 Base de datos en memoria
//                .Options;

//            _context = new DatabaseContext(options);
//            _mockMapper = new Mock<IMapper>();
//            _mockEnvironment = new Mock<IWebHostEnvironment>();
//            _mockAppSettings = new Mock<IOptions<AppSettings>>();

//            // Inicializar los controladores con el contexto real
//            _controller = new PIRsController(_context, _mockMapper.Object, _mockEnvironment.Object, _mockAppSettings.Object);
//        }

//        [Fact]
//        public async Task CreatePDF_ReturnsByteArray()
//        {
//            // Arrange
//            string htmlContent = "<html><body><h1>Test PDF</h1></body></html>";

//            // Act
//            var result = await _controller.CreatePDF(htmlContent);

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsType<byte[]>(result);
//        }

//        [Fact]
//        public async Task GeneteratePDF_ReturnsActionResult()
//        {
//            // Arrange
//            var pirIds = new List<int> { 1 };
//            _context.Add(new UserType
//            {
//                UserTypeID = 1,
//                Description = "Test",
//                IsActive = true

//            });

//            UserType userType = _context.UserTypes.Find(1);

//            _context.Add(new Users
//            {
//                UserID = 1,
//                ID = new Guid(),
//                DisplayName = "Test",
//                Email = "Test",
//                IsActive = true,
//                JobTitle = "Test",
//                UserPrincipalName = "Test",
//                PhoneNumber = "Test",
//                UserType = userType
//            });

//            _context.Add(new Supplier
//            {
//                SupplierID = 1,
//                SupplierName = "Test",
//                IsActive = true,
//                SupplierNumber = "Test",
//                CountryCode = "Test"
//            });

//            _context.Add(new Company
//            {
//                CompanyID = 1,
//                CompanyName = "Test",
//                IsActive = true,
//                Description = "Test",
//                Flags = new CompanyDataFlags
//                {
//                    DocumentationName = "Test"
//                }
//            });

//            Company company = _context.Companies.Find(1);

//            _context.Add(new VehicleModel
//            {
//                ModelID = 1,
//                Code = "Test",
//                IsActive = true,
//                Description = "Test",
//                Company = company
//            });

//            _context.Add(new DefectsCategory
//            {
//                DefectID = 1,
//                Description = "Test",
//                IsActive = true,
//                Code = "Test"
//            });

//            _context.Add(new Plants
//            {
//                PlantID = 1,
//                Description = "Test",
//                IsActive = true,
//                Code = "Test",
//            });

//            Users staff = _context.Users.Find(1);
//            Supplier supplier = _context.Suppliers.Find(1);
//            VehicleModel model = _context.VehicleModels.Find(1);
//            DefectsCategory category = _context.DefectsCategories.Find(1);
//            Plants plant = _context.Plants.Find(1);

//            _context.Add(new PartMaster
//            {
//                PartID = 1,
//                Company = company,
//                PartDescription = "Test",
//                PartNumber = "Test",
//                AditionalPartNumber = "Test",
//                IsActive = true,
//                Model = model,
//                CompasStaff = staff,
//                MotherCompanyStaff = staff,
//                SupplierInfo = supplier,
//                Plant = plant,
//            });

//            PartMaster part = _context.PartsMaster.Find(1);

//            await _context.SaveChangesAsync();
//            _context.Entry(category).State = EntityState.Detached;

//            int pirID = 1;

//            _context.PIR.AddRange(new List<PIR>
//            {
//                new PIR
//                {
//                    PIRID = pirID,
//                    ControlNumber = "PIR-001",
//                    Status = 1,
//                    Date = DateTime.UtcNow,
//                    LastMoveDate = DateTime.UtcNow,
//                    LimitDate = DateTime.UtcNow.AddDays(7),
//                    _3rdLevelEscalationDate = DateTime.UtcNow.AddDays(10),
//                    OutOfLimitNotified = false,
//                    InspectionTime = 120,
//                    ReworkTime = 30,
//                    ProductionShutdown = 0,
//                    AdministrativeCharge = 100,
//                    QuantityToCharge = 50,
//                    FollowUpStatus = 2,
//                    CloseType = 1,
//                    DefectDescription = "Falla en el ensamblaje",
//                    Area = "Producción",
//                    ScrapAt = 5,
//                    Judgement = 1,
//                    IsActive = true,
//                    _3rdLevelEscalation = false,
//                    LocalizationType = 1,

//                    // Relaciones
//                    Company = company,
//                    Model = model,
//                    MadeBy = staff,
//                    Staff = staff,
//                    CompanyStaff = staff,
//                    Supplier = supplier,
//                    Category = category,

//                    // Listas
//                    Parts = new List<ReviewedParts> { new ReviewedParts
//                    {
//                        ReviewdPartID = 1,
//                        PartInfo = part,
//                        PDSN_RAN_VIN_TRIM = "Test",
//                        Order = "Test",
//                        Tally = new PartsTally
//                        {
//                            Inspected = 1,
//                            Rejected = 10,
//                            Reworked_Scraped = 2,
//                            Accepted = 1
//                        }
//                    }},
//                    Documentation = new List<FileUpload> { new FileUpload
//                    {
//                        FileUploadId = 1,
//                        FileName = "Test",
//                        StorageFileName = "Test",
//                        ContentType = "Test",
//                        UploadDate = DateTime.UtcNow
//                    } },
//                }
//            });

//            // Act
//            var result = await _controller.GeneteratePDF(pirID);

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsAssignableFrom<ActionResult>(result);
//        }

//        [Fact]
//        public async Task GeneteratePDFMercedes_ReturnsActionResult()
//        {
//            // Arrange
//            int idPIR = 1;

//            // Act
//            var result = await _controller.GeneteratePDFMercedes(idPIR);

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsAssignableFrom<ActionResult>(result);
//        }

//        [Fact]
//        public async Task GetQRLabel_ReturnsActionResult()
//        {
//            // Arrange
//            int PIRID = 1;

//            // Act
//            var result = await _controller.GetQRLabel(PIRID);

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsAssignableFrom<ActionResult>(result);
//        }

//        [Fact]
//        public async Task CreatePDFofQR_ReturnsByteArray()
//        {
//            // Arrange
//            string htmlContent = "<html><body><h1>Test QR PDF</h1></body></html>";

//            // Act
//            var result = await _controller.CreatePDFofQR(htmlContent);

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsType<byte[]>(result);
//        }

//        [Fact]
//        public async Task Get_ReturnsPirPaginationDto()
//        {
//            // Arrange
//            int page = 1;
//            double entries = 10;
//            int StsFilter = 0;
//            int? FollowSts = null;
//            int? sortO = null;
//            string? sortL = null;
//            string? filter = null;
//            DateTime? start = null;
//            DateTime? end = null;

//            // Act
//            var result = await _controller.Get(page, entries, StsFilter, FollowSts, sortO, sortL, filter, start, end);

//            // Assert
//            var actionResult = Assert.IsType<ActionResult<PirPaginationDto>>(result);
//            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
//            var returnValue = Assert.IsType<PirPaginationDto>(okResult.Value);
//        }
//    }
//}
