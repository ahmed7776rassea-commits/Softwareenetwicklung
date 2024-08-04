// Path: Materialien_Datenbank/Materialien_Datenbank.test/Controllers/LciaMethodsCfControllerTests.cs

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
    public class LciaMethodsCfControllerTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly Mock<ILogger<LciaMethodsCfController>> _mockLogger;
        private readonly LciaMethodsCfController _controller;

        public LciaMethodsCfControllerTests()
        {
            _mockContext = new Mock<ApplicationDbContext>();
            _mockLogger = new Mock<ILogger<LciaMethodsCfController>>();
            _controller = new LciaMethodsCfController(_mockContext.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetLciaMethodsCf_ReturnsAllLciaMethodsCf()
        {
            // Arrange
            var lciaMethodsCf = new List<LciaMethodCf>
            {
                new LciaMethodCf { FLOW_uuid = "1", LCIAMethod_uuid_EF31 = "1" },
                new LciaMethodCf { FLOW_uuid = "2", LCIAMethod_uuid_EF31 = "2" }
            };
            _mockContext.Setup(ctx => ctx.LciaMethodsCf.ToListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(lciaMethodsCf);

            // Act
            var result = await _controller.GetLciaMethodsCf();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<LciaMethodCf>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<List<LciaMethodCf>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task GetLciaMethodsCfByFlow_ReturnsLciaMethodsCf_WhenFlowUuidIsValid()
        {
            // Arrange
            var lciaMethodsCf = new List<LciaMethodCf>
            {
                new LciaMethodCf { FLOW_uuid = "flowUuid", LCIAMethod_uuid_EF31 = "1" }
            };
            _mockContext.Setup(ctx => ctx.LciaMethodsCf.Where(l => l.FLOW_uuid == "flowUuid").ToListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(lciaMethodsCf);

            // Act
            var result = await _controller.GetLciaMethodsCfByFlow("flowUuid");

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<LciaMethodCf>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<List<LciaMethodCf>>(okResult.Value);
            Assert.Single(returnValue);
        }

        [Fact]
        public async Task GetLciaMethodCf_ReturnsNotFound_WhenLciaMethodCfIsNotFound()
        {
            // Arrange
            _mockContext.Setup(ctx => ctx.LciaMethodsCf.Where(l => l.FLOW_uuid == "flowUuid" && l.LCIAMethod_uuid_EF31 == "lciaMethodUuid").FirstOrDefaultAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync((LciaMethodCf)null);

            // Act
            var result = await _controller.GetLciaMethodCf("flowUuid", "lciaMethodUuid");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetLciaMethodCf_ReturnsLciaMethodCf_WhenLciaMethodCfIsFound()
        {
            // Arrange
            var lciaMethodCf = new LciaMethodCf { FLOW_uuid = "flowUuid", LCIAMethod_uuid_EF31 = "lciaMethodUuid" };
            _mockContext.Setup(ctx => ctx.LciaMethodsCf.Where(l => l.FLOW_uuid == "flowUuid" && l.LCIAMethod_uuid_EF31 == "lciaMethodUuid").FirstOrDefaultAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(lciaMethodCf);

            // Act
            var result = await _controller.GetLciaMethodCf("flowUuid", "lciaMethodUuid");

            // Assert
            var actionResult = Assert.IsType<ActionResult<LciaMethodCf>>(result);
            var returnValue = Assert.IsType<LciaMethodCf>(actionResult.Value);
            Assert.Equal("flowUuid", returnValue.FLOW_uuid);
            Assert.Equal("lciaMethodUuid", returnValue.LCIAMethod_uuid_EF31);
        }

        [Fact]
        public async Task DeleteLciaMethodCf_ReturnsNoContent_WhenLciaMethodCfIsDeleted()
        {
            // Arrange
            var lciaMethodCf = new LciaMethodCf { FLOW_uuid = "flowUuid", LCIAMethod_uuid_EF31 = "lciaMethodUuid" };
            _mockContext.Setup(ctx => ctx.LciaMethodsCf.Where(l => l.FLOW_uuid == "flowUuid" && l.LCIAMethod_uuid_EF31 == "lciaMethodUuid").FirstOrDefaultAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(lciaMethodCf);

            // Act
            var result = await _controller.DeleteLciaMethodCf("flowUuid", "lciaMethodUuid");

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteLciaMethodCf_ReturnsNotFound_WhenLciaMethodCfIsNotFound()
        {
            // Arrange
            _mockContext.Setup(ctx => ctx.LciaMethodsCf.Where(l => l.FLOW_uuid == "flowUuid" && l.LCIAMethod_uuid_EF31 == "lciaMethodUuid").FirstOrDefaultAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync((LciaMethodCf)null);

            // Act
            var result = await _controller.DeleteLciaMethodCf("flowUuid", "lciaMethodUuid");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
