using DigitalPIR.Server.Models;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.DTOs.ReporterDTOs;
using AutoMapper;
using DigitalPIR.Server.Controllers;
using DigitalPIR.Server;
using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.Configurations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using DigitalPIR.Server.Models.PIR_Models;

namespace DigitalPirTests
{
    public class ReporterTests
    {
        ReporterController _controller;
        PIRsController _PIRsController;
        private readonly DatabaseContext _dbContext;
        private readonly IMapper mapper;
        private readonly IWebHostEnvironment _environment;
        private readonly IOptions<AppSettings> _appSettings;

        public ReporterTests()
        {
            _controller = new ReporterController(_dbContext);
            _PIRsController = new PIRsController(_dbContext, mapper, _environment, _appSettings);
        }

        [Fact]
        public async Task GetGeneralPIRsTest()
        {
            //Averange

            //Act
            var result = await _controller.GetGeneralPIRs();

            //Assert
            Assert.NotNull(result);
            Assert.IsType<List<GeneralPIRsDto>>(result);
        }

        [Fact]
        public async Task GetUserPIRsTestAssert()
        {
            //Averange

            //Act
            var result = await _controller.GetUserPIRs(2);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<List<GeneralPIRsDto>>(result);
        }

        [Fact]
        public async Task GetUserPIRsTestFailed()
        {
            //Averange

            //Act
            var result = await _controller.GetUserPIRs(0);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<List<GeneralPIRsDto>>(result);
            Assert.True(result.Count == 0);
        }

        [Fact]
        public async Task GetCompanyPIRsTestAssert()
        {
            //Averange

            //Act
            var result = await _controller.GetCompanyPIRs(1);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<List<GeneralPIRsDto>>(result);
        }

        [Fact]
        public async Task GetCompanyPIRsTestFailed()
        {
            //Averange

            //Act
            var result = await _controller.GetCompanyPIRs(0);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<List<GeneralPIRsDto>>(result);
            Assert.True(result.Count == 0);
        }

        [Fact]
        public async Task GetSupplierPIRsTestAssert()
        {
            //Averange

            //Act
            var result = await _controller.GetSupplierPIRs(1);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<List<GeneralPIRsDto>>(result);
        }

        [Fact]
        public async Task GetSupplierPIRsTestFailed()
        {
            //Averange

            //Act
            var result = await _controller.GetSupplierPIRs(0);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<List<GeneralPIRsDto>>(result);
            Assert.True(result.Count == 0);
        }

        [Fact]
        public async Task GetModelPIRsTestAssert()
        {
            //Averange

            //Act
            var result = await _controller.GetModelPIRs(1);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<List<GeneralPIRsDto>>(result);
        }

        [Fact]
        public async Task GetModelPIRsTestFailed()
        {
            //Averange

            //Act
            var result = await _controller.GetModelPIRs(0);

            //Assert
            Assert.NotNull(result);
            Assert.IsType<List<GeneralPIRsDto>>(result);
            Assert.True(result.Count == 0);
        }

        [Fact]
        public async Task GetAllPIRsTest()
        {
            //Averange

            //Act
            var result = await _controller.GetAllPIRs();

            //Assert
            Assert.NotNull(result);
            Assert.IsType<List<GeneralPIRsDto>>(result);
            Assert.True(result.Count > 0);
        }

        [Fact]
        public async Task GetExcelReportTest_ReturnsOkResult()
        {
            // Arrange
            var pirIds = new List<int> { 1, 2, 3 };

            // Act
            var result = await _controller.GetExcelReportTest(pirIds);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("Excel report generated successfully.", okResult.Value);
        }
    }
}