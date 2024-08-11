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
    public class FlowsOtherControllerTests
    {
        private readonly ApplicationDbContext _context;
        private readonly FlowsOtherController _controller;

        public FlowsOtherControllerTests()
        {
            // Set up InMemory database for testing
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new ApplicationDbContext(options);
            _controller = new FlowsOtherController(_context);

            // Seed database with test data
            SeedDatabase();
        }

        private void SeedDatabase()
        {
            if (!_context.FlowsOther.Any())
            {
                _context.FlowsOther.AddRange(
                    new FlowsOther { FLOW_uuid = "flow1" },
                    new FlowsOther { FLOW_uuid = "flow2" }
                );

                _context.SaveChanges();
            }
        }

        [Fact]
        public async Task PostFlowsOther_ReturnsCreatedFlowsOther()
        {
            // Arrange
            var flowsOther = new FlowsOther { FLOW_uuid = "flow3" };

            // Act
            var result = await _controller.PostFlowsOther(flowsOther);

            // Assert
            var actionResult = Assert.IsType<ActionResult<FlowsOther>>(result);
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var returnValue = Assert.IsType<FlowsOther>(createdAtActionResult.Value);
            Assert.Equal("flow3", returnValue.FLOW_uuid);
        }

        [Fact]
        public async Task DeleteFlowsOther_ReturnsNoContent_WhenFlowsOtherExists()
        {
            // Act
            var result = await _controller.DeleteFlowsOther("flow1");

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteFlowsOther_ReturnsNotFound_WhenFlowsOtherDoesNotExist()
        {
            // Act
            var result = await _controller.DeleteFlowsOther("nonexistentFlow");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
