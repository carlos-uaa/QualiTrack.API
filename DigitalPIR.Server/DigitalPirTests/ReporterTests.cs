//using DigitalPIR.Server.Models;
//using DigitalPIR.Server.DTOs;
//using DigitalPIR.Server.DTOs.ReporterDTOs;
//using AutoMapper;
//using DigitalPIR.Server.Controllers;
//using DigitalPIR.Server;
//using Microsoft.AspNetCore.Mvc;
//using DigitalPIR.Server.Configurations;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.Extensions.Options;
//using DigitalPIR.Server.Models.PIR_Models;
//using Moq;
//using Microsoft.EntityFrameworkCore;
//using DocumentFormat.OpenXml.InkML;

//namespace DigitalPirTests
//{
//    public class ReporterTests
//    {
//        private readonly ReporterController _controller;
//        private readonly PIRsController _PIRsController;
//        private readonly DatabaseContext _context;
//        private readonly Mock<IMapper> _mockMapper;
//        private readonly Mock<IWebHostEnvironment> _mockEnvironment;
//        private readonly Mock<IOptions<AppSettings>> _mockAppSettings;

//        public ReporterTests()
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
//            _PIRsController = new PIRsController(_context, _mockMapper.Object, _mockEnvironment.Object, _mockAppSettings.Object);
//            _controller = new ReporterController(_context);
//        }

//        [Fact]
//        public async Task GetGeneralPIRsTest()
//        {
//            //Averange

//            //Act
//            var result = await _controller.GetGeneralPIRs();

//            //Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<GeneralPIRsDto>>(result);
//        }

//        [Fact]
//        public async Task GetUserPIRsTestAssert()
//        {
//            //Averange

//            //Act
//            var result = await _controller.GetUserPIRs(2);

//            //Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<GeneralPIRsDto>>(result);
//        }

//        [Fact]
//        public async Task GetUserPIRsTestFailed()
//        {
//            //Averange

//            //Act
//            var result = await _controller.GetUserPIRs(0);

//            //Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<GeneralPIRsDto>>(result);
//            Assert.True(result.Count == 0);
//        }

//        [Fact]
//        public async Task GetCompanyPIRsTestAssert()
//        {
//            //Averange

//            //Act
//            var result = await _controller.GetCompanyPIRs(1);

//            //Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<GeneralPIRsDto>>(result);
//        }

//        [Fact]
//        public async Task GetCompanyPIRsTestFailed()
//        {
//            //Averange

//            //Act
//            var result = await _controller.GetCompanyPIRs(0);

//            //Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<GeneralPIRsDto>>(result);
//            Assert.True(result.Count == 0);
//        }

//        [Fact]
//        public async Task GetSupplierPIRsTestAssert()
//        {
//            //Averange

//            //Act
//            var result = await _controller.GetSupplierPIRs(1);

//            //Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<GeneralPIRsDto>>(result);
//        }

//        [Fact]
//        public async Task GetSupplierPIRsTestFailed()
//        {
//            //Averange

//            //Act
//            var result = await _controller.GetSupplierPIRs(0);

//            //Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<GeneralPIRsDto>>(result);
//            Assert.True(result.Count == 0);
//        }

//        [Fact]
//        public async Task GetModelPIRsTestAssert()
//        {
//            //Averange

//            //Act
//            var result = await _controller.GetModelPIRs(1);

//            //Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<GeneralPIRsDto>>(result);
//        }

//        [Fact]
//        public async Task GetModelPIRsTestFailed()
//        {
//            //Averange

//            //Act
//            var result = await _controller.GetModelPIRs(0);

//            //Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<GeneralPIRsDto>>(result);
//            Assert.True(result.Count == 0);
//        }

//        [Fact]
//        public async Task GetAllPIRsTest()
//        {
//            //Averange

//            //Act
//            var result = await _controller.GetAllPIRs();

//            //Assert
//            Assert.NotNull(result);
//            Assert.IsType<List<PIR>>(result);
//        }

//        //[Fact]
//        //public async Task GetExcelReportTest_ReturnsOkResult()
//        //{
//        //    // Arrange
//        //    var pirIds = new List<int> { 1 };
//        //    _context.Add(new UserType
//        //    {
//        //        UserTypeID = 1,
//        //        Description = "Test",
//        //        IsActive = true

//        //    });

//        //    UserType userType = _context.UserTypes.Find(1);

//        //    _context.Add(new Users
//        //    {
//        //        UserID = 1,
//        //        ID = new Guid(),
//        //        DisplayName = "Test",
//        //        Email = "Test",
//        //        IsActive = true,
//        //        JobTitle = "Test",
//        //        UserPrincipalName = "Test",
//        //        PhoneNumber = "Test",
//        //        UserType = userType
//        //    });

//        //    _context.Add(new Supplier
//        //    {
//        //        SupplierID = 1,
//        //        SupplierName = "Test",
//        //        IsActive = true,
//        //        SupplierNumber = "Test",
//        //        CountryCode = "Test"
//        //    });

//        //    _context.Add(new Company
//        //    {
//        //        CompanyID = 1,
//        //        CompanyName = "Test",
//        //        IsActive = true,
//        //        Description = "Test",
//        //        Flags = new CompanyDataFlags
//        //        {
//        //            DocumentationName = "Test"
//        //        }
//        //    });

//        //    Company company = _context.Companies.Find(1);

//        //    _context.Add(new VehicleModel
//        //    {
//        //        ModelID = 1,
//        //        Code = "Test",
//        //        IsActive = true,
//        //        Description = "Test",
//        //        Company = company
//        //    });

//        //    _context.Add(new DefectsCategory
//        //    {
//        //        DefectID = 1,
//        //        Description = "Test",
//        //        IsActive = true,
//        //        Code = "Test"
//        //    });

//        //    _context.Add(new Plants
//        //    {
//        //        PlantID = 1,
//        //        Description = "Test",
//        //        IsActive = true,
//        //        Code = "Test",
//        //    });

//        //    Users staff = _context.Users.Find(1);
//        //    Supplier supplier = _context.Suppliers.Find(1);
//        //    VehicleModel model = _context.VehicleModels.Find(1);
//        //    DefectsCategory category = _context.DefectsCategories.Find(1);
//        //    Plants plant = _context.Plants.Find(1);

//        //    _context.Add(new PartMaster
//        //    {
//        //        PartID = 1,
//        //        Company = company,
//        //        PartDescription = "Test",
//        //        PartNumber = "Test",
//        //        AditionalPartNumber = "Test",
//        //        IsActive = true,
//        //        Model = model,
//        //        CompasStaff = staff,
//        //        MotherCompanyStaff = staff,
//        //        SupplierInfo = supplier,
//        //        Plant = plant,
//        //    });

//        //    PartMaster part = _context.PartsMaster.Find(1);

//        //    await _context.SaveChangesAsync();
//        //    _context.Entry(category).State = EntityState.Detached;

//        //    _context.PIR.AddRange(new List<PIR>
//        //    {
//        //        new PIR
//        //        {
//        //            PIRID = 1,
//        //            ControlNumber = "PIR-001",
//        //            Status = 1,
//        //            Date = DateTime.UtcNow,
//        //            LastMoveDate = DateTime.UtcNow,
//        //            LimitDate = DateTime.UtcNow.AddDays(7),
//        //            _3rdLevelEscalationDate = DateTime.UtcNow.AddDays(10),
//        //            OutOfLimitNotified = false,
//        //            InspectionTime = 120,
//        //            ReworkTime = 30,
//        //            ProductionShutdown = 0,
//        //            AdministrativeCharge = 100,
//        //            QuantityToCharge = 50,
//        //            FollowUpStatus = 2,
//        //            CloseType = 1,
//        //            DefectDescription = "Falla en el ensamblaje",
//        //            Area = "Producción",
//        //            ScrapAt = 5,
//        //            Judgement = 1,
//        //            IsActive = true,
//        //            _3rdLevelEscalation = false,
//        //            LocalizationType = 1,

//        //            // Relaciones
//        //            Company = company,
//        //            Model = model,
//        //            MadeBy = staff,
//        //            Staff = staff,
//        //            CompanyStaff = staff,
//        //            Supplier = supplier,
//        //            Category = category,

//        //            // Listas
//        //            Parts = new List<ReviewedParts> { new ReviewedParts 
//        //            { 
//        //                ReviewdPartID = 1, 
//        //                PartInfo = part,
//        //                PDSN_RAN_VIN_TRIM = "Test", 
//        //                Order = "Test",
//        //                Tally = new PartsTally
//        //                {
//        //                    Inspected = 1,
//        //                    Rejected = 10,
//        //                    Reworked_Scraped = 2,
//        //                    Accepted = 1
//        //                }
//        //            }},
//        //            Documentation = new List<FileUpload> { new FileUpload 
//        //            {
//        //                FileUploadId = 1,
//        //                FileName = "Test",
//        //                StorageFileName = "Test",
//        //                ContentType = "Test",
//        //                UploadDate = DateTime.UtcNow
//        //            } },
//        //        }
//        //    });

//        //    // Act
//        //    var result = await _controller.GetExcelReportTest(pirIds);
//        //    Console.WriteLine("Result"+result);

//        //    // Assert
//        //    var okResult = Assert.IsType<OkObjectResult>(result);
//        //    Assert.Equal("Excel report generated successfully.", okResult.Value);
//        //}
//    }
//}