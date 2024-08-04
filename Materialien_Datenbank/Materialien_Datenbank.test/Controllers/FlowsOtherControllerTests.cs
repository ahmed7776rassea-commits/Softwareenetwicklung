// Path: Materialien_Datenbank/Materialien_Datenbank.test/Controllers/FlowsOtherControllerTests.cs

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
    public class FlowsOtherControllerTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly FlowsOtherController _controller;

        public FlowsOtherControllerTests()
        {
            _mockContext = new Mock<ApplicationDbContext>();
            _controller = new FlowsOtherController(_mockContext.Object);
        }

        [Fact]
        public async Task GetFlowsOther_ReturnsAllFlowsOther()
        {
            // Arrange
            var flowsOther = new List<FlowsOther>
            {
                new FlowsOther { FLOW_uuid = "1" },
                new FlowsOther { FLOW_uuid = "2" }
            };
            _mockContext.Setup(ctx => ctx.FlowsOther.ToListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(flowsOther);

            // Act
            var result = await _controller.GetFlowsOther();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<FlowsOther>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<List<FlowsOther>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task GetFlowsOther_ReturnsNotFound_WhenFlowsOtherIsNotFound()
        {
            // Arrange
            _mockContext.Setup(ctx => ctx.FlowsOther.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync((FlowsOther)null);

            // Act
            var result = await _controller.GetFlowsOther("id");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetFlowsOther_ReturnsFlowsOther_WhenFlowsOtherIsFound()
        {
            // Arrange
            var flowsOther = new FlowsOther { FLOW_uuid = "id" };
            _mockContext.Setup(ctx => ctx.FlowsOther.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync(flowsOther);

            // Act
            var result = await _controller.GetFlowsOther("id");

            // Assert
            var actionResult = Assert.IsType<ActionResult<FlowsOther>>(result);
            var returnValue = Assert.IsType<FlowsOther>(actionResult.Value);
            Assert.Equal("id", returnValue.FLOW_uuid);
        }
    }
}
