using AutoMapper;
using DigitalPIR.Server;
using DigitalPIR.Server.Controllers;
using DigitalPIR.Server.Models;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalPirTests
{
    
    public class UsersTest
    {
        UserController UserController;
        private readonly DatabaseContext _context;
        private readonly Mock<IMapper> _mockMapper;
        public UsersTest()
        {
            // Configurar el contexto con una base de datos en memoria
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase") // 👈 Base de datos en memoria
                .Options;
            _context = new DatabaseContext(options);
            // Inicializar el mock del mapper
            _mockMapper = new Mock<IMapper>();
            // Inicializar los controladores con el contexto real y el mock del mapper
            UserController = new UserController(_context, _mockMapper.Object);
        }
        [Fact]
        public async Task GetUsersBySupplierId()
        {
            _context.Add(new UserType
            {
                UserTypeID = 1,
                Description = "Test",
                Position=4,
                RelationID = 1,
                IsActive = true

            });

            UserType userType = _context.UserTypes.Find(1);

            _context.Add(new Users
            {
                UserID = 1,
                ID = new Guid(),
                DisplayName = "Test",
                Email = "Test",
                IsActive = true,
                JobTitle = "Test",
                UserPrincipalName = "Test",
                PhoneNumber = "Test",
                UserType = userType
            });

            //agregamos una relacion entre el usuario y el tipo de usuario
            _context.Add(new RelationUsersUsersType
            {
                UserID = 1,
                UserTypeID = 1
            });

            var result = await UserController.GetUsersByRelationId(1);
            Assert.NotNull(result);
            Assert.IsType<List<Users>>(result);
        }
    }
}
