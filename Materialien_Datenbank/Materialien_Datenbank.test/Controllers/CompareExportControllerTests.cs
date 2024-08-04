// Path: Materialien_Datenbank/Materialien_Datenbank.test/Controllers/CompareExportControllerTests.cs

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
    public class CompareExportControllerTests : IDisposable
    {
        private readonly ILogger<CompareExportController> _mockLogger;
        private readonly CompareExportController _controller;
        private readonly ApplicationDbContext _context;

        public CompareExportControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                            .Options;

            _context = new ApplicationDbContext(options);
            _mockLogger = Mock.Of<ILogger<CompareExportController>>();
            _controller = new CompareExportController(_context, _mockLogger);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        [Fact]
        public async Task ExportCompareFlowData_ReturnsNotFound_WhenFlowsAreNotFound()
        {
            // Act
            var result = await _controller.ExportCompareFlowData("leftId", "rightId", "pdf");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task ExportCompareFlowData_ReturnsFileResult_WhenFormatIsPdf()
        {
            // Arrange
            var leftFlow = new Flow { FLOW_uuid = "leftId", FLOW_name = "Left Flow" };
            var rightFlow = new Flow { FLOW_uuid = "rightId", FLOW_name = "Right Flow" };
            _context.Flows.AddRange(leftFlow, rightFlow);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.ExportCompareFlowData("leftId", "rightId", "pdf");

            // Assert
            var fileResult = Assert.IsType<FileContentResult>(result);
            Assert.Equal("application/pdf", fileResult.ContentType);
        }

        [Fact]
        public async Task ExportCompareFlowData_ReturnsFileResult_WhenFormatIsCsv()
        {
            // Arrange
            var leftFlow = new Flow { FLOW_uuid = "leftId", FLOW_name = "Left Flow" };
            var rightFlow = new Flow { FLOW_uuid = "rightId", FLOW_name = "Right Flow" };
            _context.Flows.AddRange(leftFlow, rightFlow);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.ExportCompareFlowData("leftId", "rightId", "csv");

            // Assert
            var fileResult = Assert.IsType<FileContentResult>(result);
            Assert.Equal("text/csv", fileResult.ContentType);
        }

        [Fact]
        public async Task ExportCompareFlowData_ReturnsInternalServerError_WhenDocumentExceptionOccurs()
        {
            // Arrange
            var leftFlow = new Flow { FLOW_uuid = "leftId", FLOW_name = "Left Flow" };
            var rightFlow = new Flow { FLOW_uuid = "rightId", FLOW_name = "Right Flow" };
            _context.Flows.AddRange(leftFlow, rightFlow);
            await _context.SaveChangesAsync();

            // Simulate a DocumentException
            var mockLogger = Mock.Of<ILogger<CompareExportController>>();
            var controller = new CompareExportController(_context, mockLogger);
            var mockController = new Mock<CompareExportController>(_context, mockLogger) { CallBase = true };

            mockController.Setup(c => c.ExportCompareFlowData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
                          .ThrowsAsync(new Exception("Simulated exception"));

            // Act
            var result = await mockController.Object.ExportCompareFlowData("leftId", "rightId", "pdf");

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("Error generating PDF document", statusCodeResult.Value);
        }
    }
}
