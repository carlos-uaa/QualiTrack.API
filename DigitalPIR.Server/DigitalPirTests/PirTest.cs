

using AutoMapper;
using DigitalPIR.Server.Configurations;
using DigitalPIR.Server.Controllers;
using DigitalPIR.Server;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models.PIR_Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace DigitalPirTests
{
    public class PirTest
    {
        PIRsController _controller;
        private readonly DatabaseContext _dbContext;
        private readonly IMapper mapper;
        private readonly IWebHostEnvironment _environment;
        private readonly IOptions<AppSettings> _appSettings;

        public PirTest()
        {
            _controller = new PIRsController(_dbContext, mapper, _environment, _appSettings);
        }

        [Fact]
        public async Task CreatePDF_ReturnsByteArray()
        {
            // Arrange
            string htmlContent = "<html><body><h1>Test PDF</h1></body></html>";

            // Act
            var result = await _controller.CreatePDF(htmlContent);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<byte[]>(result);
        }

        [Fact]
        public async Task GeneteratePDF_ReturnsActionResult()
        {
            // Arrange
            int idPIR = 1;

            // Act
            var result = await _controller.GeneteratePDF(idPIR);

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<ActionResult>(result);
        }

        [Fact]
        public async Task GeneteratePDFMercedes_ReturnsActionResult()
        {
            // Arrange
            int idPIR = 1;

            // Act
            var result = await _controller.GeneteratePDFMercedes(idPIR);

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<ActionResult>(result);
        }

        [Fact]
        public async Task GetQRLabel_ReturnsActionResult()
        {
            // Arrange
            int PIRID = 1;

            // Act
            var result = await _controller.GetQRLabel(PIRID);

            // Assert
            Assert.NotNull(result);
            Assert.IsAssignableFrom<ActionResult>(result);
        }

        [Fact]
        public async Task CreatePDFofQR_ReturnsByteArray()
        {
            // Arrange
            string htmlContent = "<html><body><h1>Test QR PDF</h1></body></html>";

            // Act
            var result = await _controller.CreatePDFofQR(htmlContent);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<byte[]>(result);
        }

        [Fact]
        public async Task Get_ReturnsPirPaginationDto()
        {
            // Arrange
            int page = 1;
            double entries = 10;
            int StsFilter = 0;
            int? FollowSts = null;
            int? sortO = null;
            string? sortL = null;
            string? filter = null;
            DateTime? start = null;
            DateTime? end = null;

            // Act
            var result = await _controller.Get(page, entries, StsFilter, FollowSts, sortO, sortL, filter, start, end);

            // Assert
            var actionResult = Assert.IsType<ActionResult<PirPaginationDto>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<PirPaginationDto>(okResult.Value);
        }
    }
}
