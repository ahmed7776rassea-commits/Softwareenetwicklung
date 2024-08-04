// Path: Materialien_Datenbank/Materialien_Datenbank.test/Controllers/FlowsControllerTests.cs

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using NachhaltigekitMaterialdatenbank.Controllers;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using Xunit;

namespace NachhaltigekitMaterialdatenbank.test.Controllers
{
    public class FlowsControllerTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly Mock<ILogger<FlowsController>> _mockLogger;
        private readonly FlowsController _controller;

        public FlowsControllerTests()
        {
            _mockContext = new Mock<ApplicationDbContext>();
            _mockLogger = new Mock<ILogger<FlowsController>>();
            _controller = new FlowsController(_mockContext.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetFlows_ReturnsAllFlows()
        {
            // Arrange
            var flows = new List<Flow>
            {
                new Flow { FLOW_uuid = "1" },
                new Flow { FLOW_uuid = "2" }
            };
            _mockContext.Setup(ctx => ctx.Flows.ToListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(flows);

            // Act
            var result = await _controller.GetFlows();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<Flow>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<List<Flow>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task GetFlow_ReturnsNotFound_WhenFlowIsNotFound()
        {
            // Arrange
            _mockContext.Setup(ctx => ctx.Flows.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync((Flow)null);

            // Act
            var result = await _controller.GetFlow("id");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetFlow_ReturnsFlow_WhenFlowIsFound()
        {
            // Arrange
            var flow = new Flow { FLOW_uuid = "id" };
            _mockContext.Setup(ctx => ctx.Flows.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync(flow);

            // Act
            var result = await _controller.GetFlow("id");

            // Assert
            var actionResult = Assert.IsType<ActionResult<Flow>>(result);
            var returnValue = Assert.IsType<Flow>(actionResult.Value);
            Assert.Equal("id", returnValue.FLOW_uuid);
        }

        [Fact]
        public async Task CreateFlow_ReturnsCreatedAtActionResult()
        {
            // Arrange
            var flow = new Flow { FLOW_name = "Test Flow" };

            // Act
            var result = await _controller.CreateFlow(flow);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnValue = Assert.IsType<Flow>(createdAtActionResult.Value);
            Assert.Equal(flow.FLOW_name, returnValue.FLOW_name);
        }

        [Fact]
        public async Task DeleteFlow_ReturnsNoContent_WhenFlowIsDeleted()
        {
            // Arrange
            var flow = new Flow { FLOW_uuid = "id" };
            _mockContext.Setup(ctx => ctx.Flows.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync(flow);

            // Act
            var result = await _controller.DeleteFlow("id");

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteFlow_ReturnsNotFound_WhenFlowIsNotFound()
        {
            // Arrange
            _mockContext.Setup(ctx => ctx.Flows.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync((Flow)null);

            // Act
            var result = await _controller.DeleteFlow("id");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
