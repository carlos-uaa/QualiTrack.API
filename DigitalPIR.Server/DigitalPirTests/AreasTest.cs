//using DigitalPIR.Server;
//using DigitalPIR.Server.Controllers;
//using DigitalPIR.Server.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.InMemory;

//namespace DigitalPirTests
//{
//    public class AreasTest
//    {
//        AreasController _controller;
//        private readonly DatabaseContext _dbContext;

//        public AreasTest()
//        {
//            _controller = new AreasController(_dbContext);
//        }

//        [Fact]
//        public async Task get_returns_only_active_areas()
//        {
//            // Arrange
//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestAreasDb")
//                .Options;

//            using (var context = new DatabaseContext(options))
//            {
//                context.Areas.Add(new Areas { AreaID = 1, Code = "A1", Description = "Active Area 1", IsActive = true });
//                context.Areas.Add(new Areas { AreaID = 2, Code = "A2", Description = "Active Area 2", IsActive = true });
//                context.Areas.Add(new Areas { AreaID = 3, Code = "I1", Description = "Inactive Area", IsActive = false });
//                await context.SaveChangesAsync();

//                var controller = new AreasController(context);

//                // Act
//                var result = await controller.Get();

//                // Assert
//                var actionResult = Assert.IsType<ActionResult<List<Areas>>>(result);
//                var returnValue = Assert.IsType<List<Areas>>(actionResult.Value);
//                Assert.Equal(2, returnValue.Count);
//                Assert.All(returnValue, area => Assert.True(area.IsActive));
//            }
//        }

//        [Fact]
//        public async Task Test_Get_By_Id_Returns_Correct_Area()
//        {
//            // Arrange
//            int testID = 4;
//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestDatabase")
//                .Options;

//            using (var context = new DatabaseContext(options))
//            {
//                context.Areas.Add(new Areas { AreaID = testID, Code = "A1", Description = "Active Area 1", IsActive = true });
//                context.Areas.Add(new Areas { AreaID = 5, Code = "A2", Description = "Active Area 2", IsActive = true });
//                await context.SaveChangesAsync();

//                var controller = new AreasController(context);

//                // Act
//                var result = await controller.Get(testID);
//                var area = result.Value;

//                // Assert
//                Assert.NotNull(result);
//                Assert.IsType<Areas>(area);
//                Assert.Equal(testID, area.AreaID);
//            }
//        }

//        [Fact]
//        public async Task get_by_id_returns_null_for_nonexistent_id()
//        {
//            // Arrange
//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestAreasDb2")
//                .Options;

//            using (var context = new DatabaseContext(options))
//            {
//                context.Areas.Add(new Areas { AreaID = 6, Code = "A1", Description = "Area 1", IsActive = true });
//                await context.SaveChangesAsync();

//                var controller = new AreasController(context);

//                // Act
//                var result = await controller.Get(999);

//                // Assert
//                var actionResult = Assert.IsType<ActionResult<Areas>>(result);
//                Assert.Null(actionResult.Value);
//            }
//        }

//        [Fact]
//        public async Task Test_GetDeleted_Returns_Inactive_Areas()
//        {
//            // Arrange
//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestDatabase")
//                .Options;

//            using (var context = new DatabaseContext(options))
//            {
//                context.Areas.Add(new Areas { AreaID = 7, Code = "A1", Description = "Area 1", IsActive = false });
//                context.Areas.Add(new Areas { AreaID = 8, Code = "A2", Description = "Area 2", IsActive = false });
//                context.Areas.Add(new Areas { AreaID = 9, Code = "A3", Description = "Area 3", IsActive = true });
//                await context.SaveChangesAsync();

//                var controller = new AreasController(context);

//                // Act
//                var result = await controller.GetDeleted();
//                var areas = result.Value;

//                // Assert
//                Assert.NotNull(result);
//                Assert.Equal(2, areas.Count);
//            }
//        }

//        [Fact]
//        public async Task Test_Post_Creates_New_Area()
//        {
//            // Arrange
//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestDatabase")
//                .Options;

//            using (var context = new DatabaseContext(options))
//            {
//                var controller = new AreasController(context);
//                var newArea = new Areas { Code = "A001", Description = "New Area", IsActive = true };

//                // Act
//                var result = await controller.Post(newArea);
//                var createdAtRouteResult = result as CreatedAtRouteResult;

//                // Assert
//                Assert.NotNull(result);
//                Assert.IsType<CreatedAtRouteResult>(createdAtRouteResult);
//                Assert.Equal("getArea", createdAtRouteResult.RouteName);

//                var areaInDb = await context.Areas.FirstOrDefaultAsync(a => a.Code == "A001");
//                Assert.NotNull(areaInDb);
//            }
//        }

//        [Fact]
//        public async Task TestPutUpdatesExistingArea()
//        {
//            // Arrange
//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestDatabase")
//                .EnableSensitiveDataLogging()
//                .Options;

//            using (var context = new DatabaseContext(options))
//            {
//                var controller = new AreasController(context);
//                var area = new Areas { AreaID = 100, Code = "A1", Description = "Area 1", IsActive = true };
//                context.Areas.Add(area);
//                await context.SaveChangesAsync();

//                area.Code = "A1-Updated";
//                area.Description = "Area 1 Updated";

//                // Act
//                var result = await controller.Put(area);

//                // Assert
//                var actionResult = Assert.IsType<CreatedAtRouteResult>(result);
//                var returnValue = actionResult.Value as Areas;
//                Assert.Equal("A1-Updated", returnValue.Code);
//                Assert.Equal("Area 1 Updated", returnValue.Description);
//            }
//        }

//        [Fact]
//        public async Task TestLogicDeleteSetsIsActiveFalse()
//        {
//            // Arrange
//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestDatabase")
//                .Options;

//            using (var context = new DatabaseContext(options))
//            {
//                var controller = new AreasController(context);
//                var area = new Areas { AreaID = 11, Code = "A2", Description = "Area 2", IsActive = true };
//                context.Areas.Add(area);
//                await context.SaveChangesAsync();

//                // Act
//                var result = await controller.LogicDelete(11);

//                // Assert
//                Assert.IsType<OkResult>(result);
//                var deletedArea = await context.Areas.FindAsync(11);
//                Assert.False(deletedArea.IsActive);
//            }
//        }

//        [Fact]
//        public async Task TestDeleteRemovesAreaFromDatabase()
//        {
//            // Arrange
//            int itemID = 20;

//            var options = new DbContextOptionsBuilder<DatabaseContext>()
//                .UseInMemoryDatabase(databaseName: "TestDatabase")
//                .EnableSensitiveDataLogging()
//                .Options;

//            using (var context = new DatabaseContext(options))
//            {
//                var controller = new AreasController(context);
//                var area = new Areas { AreaID = itemID, Code = "A3", Description = "Area 3", IsActive = true };
//                context.Areas.Add(area);
//                await context.SaveChangesAsync();
//                context.Entry(area).State = EntityState.Detached;

//                // Act
//                var result = await controller.Delete(itemID);

//                // Assert
//                Assert.IsType<OkResult>(result);
//                var deletedArea = await context.Areas.FindAsync(itemID);
//                Assert.Null(deletedArea);
//            }
//        }
//    }
//}