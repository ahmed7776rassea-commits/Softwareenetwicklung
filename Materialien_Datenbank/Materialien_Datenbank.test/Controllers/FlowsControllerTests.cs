using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NachhaltigekitMaterialdatenbank.Controllers;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace NachhaltigekitMaterialdatenbank.test.Controllers
{
    public class FlowsControllerTests
    {
        private readonly ApplicationDbContext _context;
        private readonly FlowsController _controller;
        private readonly ILogger<FlowsController> _logger;

        public FlowsControllerTests()
        {
            // Set up InMemory database for testing
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new ApplicationDbContext(options);
            _logger = new Logger<FlowsController>(new LoggerFactory());
            _controller = new FlowsController(_context, _logger);

            // Seed database with test data
            SeedDatabase();
        }

        private void SeedDatabase()
        {
            if (!_context.Flows.Any())
            {
                _context.Flows.AddRange(
                    new Flow { FLOW_uuid = Guid.NewGuid().ToString(), /* Add other properties if needed */ },
                    new Flow { FLOW_uuid = Guid.NewGuid().ToString(), /* Add other properties if needed */ }
                );

                _context.SaveChanges();
            }
        }

        [Fact]
        public async Task GetFlows_ReturnsAllFlows()
        {
            // Act
            var result = await _controller.GetFlows();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnValue = Assert.IsType<List<Flow>>(okResult.Value);
            Assert.True(returnValue.Count > 0);
        }

        [Fact]
        public async Task GetFlow_ReturnsFlow_WhenFlowExists()
        {
            // Arrange
            var existingFlow = _context.Flows.First();

            // Act
            var result = await _controller.GetFlow(existingFlow.FLOW_uuid);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnValue = Assert.IsType<Flow>(okResult.Value);
            Assert.Equal(existingFlow.FLOW_uuid, returnValue.FLOW_uuid);
        }

        [Fact]
        public async Task GetFlow_ReturnsNotFound_WhenFlowDoesNotExist()
        {
            // Act
            var result = await _controller.GetFlow("nonexistentFlow");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task CreateFlow_ReturnsCreatedFlow()
        {
            // Arrange
            var newFlow = new Flow { FLOW_uuid = Guid.NewGuid().ToString(), /* Add other properties if needed */ };

            // Act
            var result = await _controller.CreateFlow(newFlow);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnValue = Assert.IsType<Flow>(createdAtActionResult.Value);
            Assert.Equal(newFlow.FLOW_uuid, returnValue.FLOW_uuid);
        }

        [Fact]
        public async Task UpdateFlow_ReturnsBadRequest_WhenIdMismatch()
        {
            // Arrange
            var existingFlow = _context.Flows.First();
            var updatedFlow = new Flow { FLOW_uuid = "mismatch", /* Update properties as needed */ };

            // Act
            var result = await _controller.UpdateFlow(existingFlow.FLOW_uuid, updatedFlow);

            // Assert
            Assert.IsType<BadRequestResult>(result);
        }

        [Fact]
        public async Task DeleteFlow_ReturnsNoContent_WhenFlowExists()
        {
            // Arrange
            var existingFlow = _context.Flows.First();

            // Act
            var result = await _controller.DeleteFlow(existingFlow.FLOW_uuid);

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteFlow_ReturnsNotFound_WhenFlowDoesNotExist()
        {
            // Act
            var result = await _controller.DeleteFlow("nonexistentFlow");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
