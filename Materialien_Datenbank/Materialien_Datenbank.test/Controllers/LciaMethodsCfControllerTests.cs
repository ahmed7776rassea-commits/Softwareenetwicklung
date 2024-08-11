using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NachhaltigekitMaterialdatenbank.Controllers;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using Xunit;

namespace NachhaltigekitMaterialdatenbank.test.Controllers
{
    public class LciaMethodsCfControllerTests
    {
        private readonly ApplicationDbContext _context;
        private readonly LciaMethodsCfController _controller;
        private readonly ILogger<LciaMethodsCfController> _logger;

        public LciaMethodsCfControllerTests()
        {
            // Set up InMemory database for testing
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase("TestDatabase")
                .Options;

            _context = new ApplicationDbContext(options);
            _logger = new Logger<LciaMethodsCfController>(new LoggerFactory());

            _controller = new LciaMethodsCfController(_context, _logger);

            // Seed database with test data
            SeedDatabase();
        }

        private void SeedDatabase()
        {
            if (!_context.LciaMethodsCf.Any())
            {
                _context.LciaMethodsCf.Add(new LciaMethodCf
                {
                    FLOW_uuid = "flowUuid1",
                    LCIAMethod_uuid_EF31 = "lciaMethodUuid1"
                });

                _context.LciaMethodsCf.Add(new LciaMethodCf
                {
                    FLOW_uuid = "flowUuid2",
                    LCIAMethod_uuid_EF31 = "lciaMethodUuid2"
                });

                _context.SaveChanges();
            }
        }

        [Fact]
        public async Task DeleteLciaMethodCf_ReturnsNoContent_WhenLciaMethodCfIsDeleted()
        {
            // Act
            var result = await _controller.DeleteLciaMethodCf("flowUuid1", "lciaMethodUuid1");

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeleteLciaMethodCf_ReturnsNotFound_WhenLciaMethodCfIsNotFound()
        {
            // Act
            var result = await _controller.DeleteLciaMethodCf("flowUuidNotFound", "lciaMethodUuidNotFound");

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}
