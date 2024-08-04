using System;
using System.Linq.Expressions;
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
    public class ExportControllerTests : IDisposable
    {
        private readonly ILogger<ExportController> _mockLogger;
        private readonly ExportController _controller;
        private readonly ApplicationDbContext _context;

        public ExportControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                            .Options;

            _context = new ApplicationDbContext(options);
            _mockLogger = Mock.Of<ILogger<ExportController>>();
            _controller = new ExportController(_context, _mockLogger);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task ExportFlowData_ReturnsNotFound_WhenFlowIsNotFound()
        {
            // Act
            var result = await _controller.ExportFlowData("id", "pdf");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task ExportFlowData_ReturnsFileResult_WhenFormatIsPdf()
        {
            // Arrange
            var flow = new Flow { FLOW_uuid = "id", FLOW_name = "Test Flow" };
            _context.Flows.Add(flow);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.ExportFlowData("id", "pdf");

            // Assert
            var fileResult = Assert.IsType<FileContentResult>(result);
            Assert.Equal("application/pdf", fileResult.ContentType);
        }

        [Fact]
        public async Task ExportFlowData_ReturnsFileResult_WhenFormatIsCsv()
        {
            // Arrange
            var flow = new Flow { FLOW_uuid = "id", FLOW_name = "Test Flow" };
            _context.Flows.Add(flow);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.ExportFlowData("id", "csv");

            // Assert
            var fileResult = Assert.IsType<FileContentResult>(result);
            Assert.Equal("text/csv", fileResult.ContentType);
        }

        [Fact]
        public async Task ExportFlowData_ReturnsInternalServerError_WhenExceptionOccurs()
        {
            // Arrange
            var flow = new Flow { FLOW_uuid = "id", FLOW_name = "Test Flow" };
            _context.Flows.Add(flow);
            await _context.SaveChangesAsync();

            var mockLogger = Mock.Of<ILogger<ExportController>>();
            var mockContext = new Mock<ApplicationDbContext>();
            mockContext.Setup(c => c.Flows.FindAsync("id")).ReturnsAsync(flow);
            var controller = new ExportController(mockContext.Object, mockLogger);

            // Simulate an exception
            mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new Exception("Simulated exception"));

            // Act
            var result = await controller.ExportFlowData("id", "pdf");

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("Internal server error", statusCodeResult.Value);
        }
    }
}
