using AutoMapper;
using DigitalPIR.Server;
using DigitalPIR.Server.Controllers;
using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.Models;
using DigitalPIR.Server.DTOs;

namespace DigitalPirTests
{
    public class SortingReportTests
    {
        SortingReportsController _controller;
        private readonly DatabaseContext _dbContext;
        private readonly IMapper mapper;

        public SortingReportTests()
        {
            _controller = new SortingReportsController(_dbContext, mapper);
        }

        [Fact]
        public async void GetAll_Reports_Success()
        {
            //Averange

            //Act
            //var result = await _controller.GetReports(1, 20);
            //var resultType = result.Result as OkObjectResult;
            //var resultList = resultType.Value as List<SortReport>;

            ////Assert
            //Assert.NotNull(result);
            //Assert.IsType<List<SortReport>>(resultType.Value);
        }

        [Fact]
        public async void Get_report_by_id()
        {
            //Avetange
            int validID = 1;
            int invalidID = -1;

            //Act
            var successResult = await _controller.Details(validID);
            var errorResult = await _controller.Details(invalidID);
            var successModel = successResult.Result as OkObjectResult;
            var fetchedReport = successModel.Value as SortReport;

            //Assert
            Assert.IsType<OkObjectResult>(successResult);
            Assert.IsType<NotFoundResult>(errorResult);
            Assert.Equal(1, fetchedReport.ReporttID);
        }

        [Fact]
        public async void Create_Sorting_Report()
        {
            SortingReportDto report = new SortingReportDto()
            {
                ReportID = 0,
                PQAStaffID = 6,
                Date = DateTime.Now,
                SupplierID = 11,
                ControlNumber ="SX1223-0004",
                SortingMotive = 1,
                GroupID = 1,
                SortingCompany = "Test",
                InspectionReason = "Testing with this report",

            };
        }
    }
}