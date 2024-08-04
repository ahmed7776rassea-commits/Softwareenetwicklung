// Path: Materialien_Datenbank/Materialien_Datenbank.test/Controllers/LciaMethodsControllerTests.cs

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
    public class LciaMethodsControllerTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly LciaMethodsController _controller;

        public LciaMethodsControllerTests()
        {
            _mockContext = new Mock<ApplicationDbContext>();
            _controller = new LciaMethodsController(_mockContext.Object);
        }

        [Fact]
        public async Task GetLciaMethods_ReturnsAllLciaMethods()
        {
            // Arrange
            var lciaMethods = new List<LciaMethod>
            {
                new LciaMethod { LCIAMethod_uuid_EF31 = "1" },
                new LciaMethod { LCIAMethod_uuid_EF31 = "2" }
            };
            _mockContext.Setup(ctx => ctx.LciaMethods.ToListAsync(It.IsAny<CancellationToken>())).ReturnsAsync(lciaMethods);

            // Act
            var result = await _controller.GetLciaMethods();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<LciaMethod>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var returnValue = Assert.IsType<List<LciaMethod>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task GetLciaMethod_ReturnsNotFound_WhenLciaMethodIsNotFound()
        {
            // Arrange
            _mockContext.Setup(ctx => ctx.LciaMethods.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync((LciaMethod)null);

            // Act
            var result = await _controller.GetLciaMethod("id");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetLciaMethod_ReturnsLciaMethod_WhenLciaMethodIsFound()
        {
            // Arrange
            var lciaMethod = new LciaMethod { LCIAMethod_uuid_EF31 = "id" };
            _mockContext.Setup(ctx => ctx.LciaMethods.FindAsync("id", It.IsAny<CancellationToken>())).ReturnsAsync(lciaMethod);

            // Act
            var result = await _controller.GetLciaMethod("id");

            // Assert
            var actionResult = Assert.IsType<ActionResult<LciaMethod>>(result);
            var returnValue = Assert.IsType<LciaMethod>(actionResult.Value);
            Assert.Equal("id", returnValue.LCIAMethod_uuid_EF31);
        }
    }
}
