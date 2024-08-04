// Path: Materialien_Datenbank/Materialien_Datenbank.test/Controllers/FlowPropertiesControllerTests.cs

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
    public class FlowPropertiesControllerTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly FlowPropertiesController _controller;

        public FlowPropertiesControllerTests()
        {
            _mockContext = new Mock<ApplicationDbContext>();
            _controller = new FlowPropertiesController(_mockContext.Object);
        }

        [Fact]
        public async Task GetFlowProperties_ReturnsAllFlowProperties()
        {
            // Arrange
            var flowProperties = new List<FlowProperty>
            {
                new FlowProperty { UUID = "1" },
                new FlowProperty { UUID = "2" }
            };
            _mockContext.Setup(ctx => ctx.FlowProperties.ToListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(flowProperties);

            // Act
            var result = await _controller.GetFlowProperties();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<FlowProperty>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<List<FlowProperty>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task GetFlowProperty_ReturnsNotFound_WhenFlowPropertyIsNotFound()
        {
            // Arrange
            _mockContext.Setup(ctx => ctx.FlowProperties.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync((FlowProperty)null);

            // Act
            var result = await _controller.GetFlowProperty("id");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetFlowProperty_ReturnsFlowProperty_WhenFlowPropertyIsFound()
        {
            // Arrange
            var flowProperty = new FlowProperty { UUID = "id" };
            _mockContext.Setup(ctx => ctx.FlowProperties.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync(flowProperty);

            // Act
            var result = await _controller.GetFlowProperty("id");

            // Assert
            var actionResult = Assert.IsType<ActionResult<FlowProperty>>(result);
            var returnValue = Assert.IsType<FlowProperty>(actionResult.Value);
            Assert.Equal("id", returnValue.UUID);
        }
    }
}
