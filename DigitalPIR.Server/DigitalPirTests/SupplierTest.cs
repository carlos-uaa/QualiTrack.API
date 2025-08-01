//using AutoMapper;
//using DigitalPIR.Server;
//using DigitalPIR.Server.Controllers;
//using DigitalPIR.Server.DTOs;
//using DigitalPIR.Server.Models;
//using Microsoft.EntityFrameworkCore;
//using Moq;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace DigitalPirTests
//{
//    public class SupplierTest
//    {
//        SupplierController supplierController;
//        private readonly DatabaseContext _context;
//        private readonly Mock<IMapper> _mapper;

//        public SupplierTest()
//        {
//            // Configurar el contexto con una base de datos en memoria
//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestDatabase") // 👈 Base de datos en memoria
//                .Options;
//            _mapper = new Mock<IMapper>();
//            _context = new DatabaseContext(options);

//            supplierController = new SupplierController( _context,_mapper.Object);
//        }
//        [Fact]
//        public async Task AddsupplierUserInfoToSupplier()
//        {
//            // Arrange
//            var supplier = new Supplier
//            {
//                SupplierID = 1,
//                SupplierName = "Test Supplier",
//                IsActive = true
//            };
//            _context.Suppliers.Add(supplier);
//            await _context.SaveChangesAsync();

//            var supInfo = new SupplierUserInfoDto
//            {
//                SupplierUserID = 1,
//                Name = "Test User",
//                Email= "EmailTest@gg.com",
//                PhoneNumber = "1234567890"

//            };
//            var type = "WP";
//            // Act
//            var result = await supplierController.AddSupplierUserInfoToSupplier( supInfo, supplier.SupplierID, type);
//            // Assert
//            Assert.NotNull(result);
//            Assert.IsType<ServiceResponse<bool>>(result);
//            Assert.True(result.Value.Success);

//        }
//        [Fact]
//        public async Task UpdateSupplierUserInfo()
//        {
//            var supInfo = new SupplierUserInfo
//            {
//                SupplierUserID = 1,
//                Name = "Test User",
//                Email = "EmailTest@gg.com",
//                PhoneNumber = "1234567890"

//            };
//            await _context.SupplierUserInfo.AddAsync(supInfo);
//            await _context.SaveChangesAsync();

//            var result = await supplierController.UpdateSupplierUserInfo(new SupplierUserInfoDto { SupplierUserID=0,Name="new test",Email="newEmail@test", PhoneNumber="98888"});

//            Assert.NotNull(result);
//            Assert.IsType<ServiceResponse<bool>>(result);
//            Assert.True(result.Value.Success);
//        }
//        [Fact]
//        public async Task DeleteSupplierUserInfo()
//        {
//            var supInfo = new SupplierUserInfo
//            {
//                SupplierUserID = 1,
//                Name = "Test User",
//                Email = "EmailTest@gg.com",
//                PhoneNumber = "1234567890"

//            };
//            await _context.SupplierUserInfo.AddAsync(supInfo);
//            await _context.SaveChangesAsync();

//            var supplier = new Supplier
//            {
//                SupplierID = 2,
//                SupplierName = "Test Supplier",
//                IsActive = true,
//                WindowPerson = supInfo
//            };
//            _context.Suppliers.Add(supplier);
//            await _context.SaveChangesAsync();

//            var supplierUserInfoId = supInfo.SupplierUserID;
//            var supplierId = supplier.SupplierID;
//            var type = "WP"; // Assuming "WP" is the type for WindowPerson
//            var result = await supplierController.DeleteSupplierUserInfo( supplierUserInfoId,supplierId,type);

//            // Assert
//            Assert.NotNull(result);
//            Assert.IsType<ServiceResponse<bool>>(result);
//            Assert.True(result.Value.Success);
//        }
//    }
//}
