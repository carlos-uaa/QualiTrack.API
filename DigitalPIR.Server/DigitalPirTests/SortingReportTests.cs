//using AutoMapper;
//using DigitalPIR.Server;
//using DigitalPIR.Server.Controllers;
//using Microsoft.AspNetCore.Mvc;
//using DigitalPIR.Server.Models;
//using DigitalPIR.Server.DTOs;
//using Moq;
//using Microsoft.EntityFrameworkCore;
//using DigitalPIR.Server.DTOs.SortReportsDtos;

//namespace DigitalPirTests
//{
//    public class SortingReportTests
//    {
//        private readonly SortingReportsController _controller;
//        private readonly DatabaseContext _context;
//        private readonly IMapper _mapper;

//        public SortingReportTests()
//        {
//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestDB")
//                .Options;

//            _context = new DatabaseContext(options);

//            var mockMapper = new Mock<IMapper>();
//            _mapper = mockMapper.Object;

//            _controller = new SortingReportsController(_context, _mapper);

//        }


//        [Fact]
//        public async Task GetAll_Reports_Success()
//        {
//            // Arrange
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

//            _context.Add(new Groups
//            {
//                GroupID = 1,
//                Code = "Test",
//                Description = "Test",
//                IsActive = true
//            });

//            Users staff = _context.Users.Find(1);
//            Supplier supplier = _context.Suppliers.Find(1);
//            Groups group = _context.Groups.Find(1);

//            _context.Add(new SortReport
//            {
//                ReporttID = 2,
//                ControlNumber = "SX1223-0004",
//                InspectionReason = "Test",
//                SortingCompany = "Test",
//                PQAStaff = staff,
//                Date = new DateTime(),
//                Supplier = supplier,
//                SortingMotive = 1,
//                Group = group,
//                SupplierStaffName = "TestName",
//                SupplierStaffPhone = "TestPhone",
//                SortingStaffName = "TestName",
//                SortingStaffPhone = "TestPhone",
//                IsActive = true,
//                Status = 1
//            });
//            _context.SaveChanges();

//            // Act
//            var result = await _controller.GetReports(1, 20, null, null, null, null, null);
//            var resultType = result.Result as OkObjectResult;
//            var paginationDto = resultType?.Value as SortReportPaginationDto;
//            var resultList = paginationDto?.SortReports;

//            // Assert
//            Assert.NotNull(result);
//            Assert.NotNull(paginationDto);
//            Assert.NotNull(resultList);
//            Assert.IsType<List<SortReportPaginationElementDto>>(resultList);
//        }

//        [Fact]
//        public async Task Get_report_by_id()
//        {
//            // Arrange
//            int validID = 3;
//            int invalidID = -1;

//            _context.Add(new UserType
//            {
//                UserTypeID = 2,
//                Description = "Test",
//                IsActive = true

//            });

//            UserType userType = _context.UserTypes.Find(1);

//            _context.Add(new Users
//            {
//                UserID = 2,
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
//                SupplierID = 2,
//                SupplierName = "Test",
//                IsActive = true,
//                SupplierNumber = "Test",
//                CountryCode = "Test"
//            });

//            _context.Add(new Groups
//            {
//                GroupID = 2,
//                Code = "Test",
//                Description = "Test",
//                IsActive = true
//            });

//            Users staff = _context.Users.Find(1);
//            Supplier supplier = _context.Suppliers.Find(1);
//            Groups group = _context.Groups.Find(1);

//            _context.Add(new SortReport
//            {
//                ReporttID = validID,
//                ControlNumber = "SX1223-0004",
//                InspectionReason = "Test",
//                SortingCompany = "Test",
//                PQAStaff = staff,
//                Date = new DateTime(),
//                Supplier = supplier,
//                SortingMotive = 1,
//                Group = group,
//                SupplierStaffName = "TestName",
//                SupplierStaffPhone = "TestPhone",
//                SortingStaffName = "TestName",
//                SortingStaffPhone = "TestPhone",
//                IsActive = true,
//                Status = 1
//            });
//            _context.SaveChanges();

//            // Act
//            var successResult = await _controller.Details(validID);
//            var errorResult = await _controller.Details(invalidID);
//            var successModel = successResult?.Value;

//            // Assert
//            Assert.NotNull(successResult);
//            Assert.NotNull(successModel);
//            Assert.IsType<ActionResult<SortReport>>(successResult);
//            Assert.IsType<NotFoundResult>(errorResult.Result);
//            Assert.Equal(validID, successModel.ReporttID);
//        }

//        [Fact]
//        public async Task Create_Sorting_Report()
//        {
//            // Arrange
//            SortingReportDto report = new SortingReportDto()
//            {
//                ReportID = 0,
//                PQAStaffID = 1,
//                Date = DateTime.Now,
//                SupplierID = 1,
//                ControlNumber = "SX1223",
//                SortingMotive = 1,
//                GroupID = 1,
//                SortingCompany = "Test",
//                InspectionReason = "Testing with this report",
//                SupplierStaffName = "Test",
//                SupplierStaffPhone = "Test",
//                ReportEntries = new List<ReportEntry>(),
//                PIRID = 0,
//                NGTicketID = 0
//            };

//            // Act
//            var result = await _controller.Post(report);
//            var resultValue = result.Value;
//            var createdReport = await _controller.Details(resultValue);

//            // Assert
//            Assert.NotNull(result);
//            Assert.NotNull(createdReport);
//            Assert.Equal("SX1223-0001", createdReport.Value.ControlNumber);
//        }
//    }

//}