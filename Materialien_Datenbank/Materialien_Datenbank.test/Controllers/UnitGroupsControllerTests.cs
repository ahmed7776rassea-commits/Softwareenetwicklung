using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NachhaltigekitMaterialdatenbank.Controllers;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace NachhaltigekitMaterialdatenbank.test.Controllers
{
    public class UnitGroupsControllerTests
    {
        private readonly ApplicationDbContext _context;
        private readonly UnitGroupsController _controller;
        private readonly ILogger<UnitGroupsController> _logger;

        public UnitGroupsControllerTests()
        {
            // Set up InMemory database for testing
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new ApplicationDbContext(options);
            _logger = new Logger<UnitGroupsController>(new LoggerFactory());

            _controller = new UnitGroupsController(_context);

            // Seed database with test data
            SeedDatabase();
        }

        private void SeedDatabase()
        {
            if (!_context.UnitGroups.Any())
            {
                _context.UnitGroups.Add(new UnitGroup
                {
                    UUID = "group1",
                    name_cache = "Group 1"
                });

                _context.UnitGroups.Add(new UnitGroup
                {
                    UUID = "group2",
                    name_cache = "Group 2"
                });

                _context.SaveChanges();
            }
        }

        [Fact]
        public async Task PutUnitGroup_ReturnsBadRequest_WhenIdMismatch()
        {
            // Arrange
            var unitGroup = new UnitGroup { UUID = "group1", name_cache = "Updated Group" };

            // Act
            var result = await _controller.PutUnitGroup("wrongId", unitGroup);

            // Assert
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task PostUnitGroup_ReturnsCreatedUnitGroup()
        {
            // Arrange
            var unitGroup = new UnitGroup { UUID = "group3", name_cache = "Group 3" };

            // Act
            var result = await _controller.PostUnitGroup(unitGroup);

            // Assert
            var actionResult = Assert.IsType<ActionResult<UnitGroup>>(result);
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var returnValue = Assert.IsType<UnitGroup>(createdAtActionResult.Value);
            Assert.Equal("group3", returnValue.UUID);
            Assert.Equal("Group 3", returnValue.name_cache);
        }

        [Fact]
        public async Task DeleteUnitGroup_ReturnsNoContent_WhenUnitGroupExists()
        {
            // Act
            var result = await _controller.DeleteUnitGroup("group1");

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteUnitGroup_ReturnsNotFound_WhenUnitGroupDoesNotExist()
        {
            // Act
            var result = await _controller.DeleteUnitGroup("nonexistentGroup");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
