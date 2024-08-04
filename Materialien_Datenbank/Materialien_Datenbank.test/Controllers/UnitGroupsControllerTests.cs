using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Moq;
using NachhaltigekitMaterialdatenbank.Controllers;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using Xunit;

namespace NachhaltigekitMaterialdatenbank.test.Controllers
{
    public class UnitGroupsControllerTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly UnitGroupsController _controller;

        public UnitGroupsControllerTests()
        {
            _mockContext = new Mock<ApplicationDbContext>();
            _controller = new UnitGroupsController(_mockContext.Object);
        }

        [Fact]
        public async Task GetUnitGroups_ReturnsAllUnitGroups()
        {
            // Arrange
            var unitGroups = new List<UnitGroup>
            {
                new UnitGroup { UUID = "1" },
                new UnitGroup { UUID = "2" }
            };
            _mockContext.Setup(ctx => ctx.UnitGroups.ToListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(unitGroups);

            // Act
            var result = await _controller.GetUnitGroups();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<UnitGroup>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<List<UnitGroup>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task GetUnitGroup_ReturnsNotFound_WhenUnitGroupIsNotFound()
        {
            // Arrange
            _mockContext.Setup(ctx => ctx.UnitGroups.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync((UnitGroup)null);

            // Act
            var result = await _controller.GetUnitGroup("id");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetUnitGroup_ReturnsUnitGroup_WhenUnitGroupIsFound()
        {
            // Arrange
            var unitGroup = new UnitGroup { UUID = "id" };
            _mockContext.Setup(ctx => ctx.UnitGroups.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync(unitGroup);

            // Act
            var result = await _controller.GetUnitGroup("id");

            // Assert
            var actionResult = Assert.IsType<ActionResult<UnitGroup>>(result);
            var returnValue = Assert.IsType<UnitGroup>(actionResult.Value);
            Assert.Equal("id", returnValue.UUID);
        }

        [Fact]
        public async Task PutUnitGroup_ReturnsNoContent_WhenUnitGroupIsUpdated()
        {
            // Arrange
            var unitGroup = new UnitGroup { UUID = "id" };
            _mockContext.Setup(ctx => ctx.UnitGroups.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync(unitGroup);

            // Act
            var result = await _controller.PutUnitGroup("id", unitGroup);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task PutUnitGroup_ReturnsNotFound_WhenUnitGroupIsNotFound()
        {
            // Arrange
            _mockContext.Setup(ctx => ctx.UnitGroups.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync((UnitGroup)null);

            // Act
            var result = await _controller.PutUnitGroup("id", new UnitGroup { UUID = "id" });

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task PostUnitGroup_ReturnsCreatedAtActionResult()
        {
            // Arrange
            var unitGroup = new UnitGroup { UUID = "Test Group" };

            // Act
            var result = await _controller.PostUnitGroup(unitGroup);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnValue = Assert.IsType<UnitGroup>(createdAtActionResult.Value);
            Assert.Equal(unitGroup.UUID, returnValue.UUID);
        }

        [Fact]
        public async Task DeleteUnitGroup_ReturnsNoContent_WhenUnitGroupIsDeleted()
        {
            // Arrange
            var unitGroup = new UnitGroup { UUID = "id" };
            _mockContext.Setup(ctx => ctx.UnitGroups.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync(unitGroup);

            // Act
            var result = await _controller.DeleteUnitGroup("id");

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteUnitGroup_ReturnsNotFound_WhenUnitGroupIsNotFound()
        {
            // Arrange
            _mockContext.Setup(ctx => ctx.UnitGroups.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync((UnitGroup)null);

            // Act
            var result = await _controller.DeleteUnitGroup("id");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
