using AutoMapper;
using DigitalPIR.Server;
using DigitalPIR.Server.Configurations;
using DigitalPIR.Server.Controllers;
using DigitalPIR.Server.DTOs;
using DigitalPIR.Server.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalPirTests
{
    public class UsersTypeTest
    {

        UserTypeController _controller;
        private readonly DatabaseContext _context;

        public UsersTypeTest()
        {
            // Configurar el contexto con una base de datos en memoria
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase") // 👈 Base de datos en memoria
                .Options;

            _context = new DatabaseContext(options);


            // Inicializar los controladores con el contexto real
            _controller = new UserTypeController(_context);
        }

    
    [Fact]
        public async Task GetAlternativeUsersTypeByUsersId()
        {
            _context.Add(new UserType
            {
                UserTypeID = 1,
                Description = "Test",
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
           
            var result = await _controller.GetAlternativeUsersTypeByUsersId(1);
            Assert.NotNull(result);
            Assert.IsType<ActionResult<List<GetUsersTypeDto>>>(result);
        }

    }
}
