using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    public class LciaMethodsControllerTests
    {
        private readonly LciaMethodsController _controller;
        private readonly ApplicationDbContext _context;

        public LciaMethodsControllerTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase_" + Guid.NewGuid())
                .Options;

            _context = new ApplicationDbContext(options);
            _controller = new LciaMethodsController(_context);
        }

        private LciaMethod CreateLciaMethod(string id)
        {
            return new LciaMethod
            {
                LCIAMethod_uuid_EF31 = id
            };
        }

        [Fact]
        public async Task GetLciaMethod_ReturnsNotFound_WhenLciaMethodIsNotFound()
        {
            // Act
            var result = await _controller.GetLciaMethod("non-existing-id");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task GetLciaMethod_ReturnsLciaMethod_WhenLciaMethodIsFound()
        {
            // Arrange
            var lciaMethod = CreateLciaMethod("id");
            _context.LciaMethods.Add(lciaMethod);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetLciaMethod("id");

            // Assert
            var actionResult = Assert.IsType<ActionResult<LciaMethod>>(result);
            var returnValue = Assert.IsType<LciaMethod>(actionResult.Value);
            Assert.Equal("id", returnValue.LCIAMethod_uuid_EF31);
        }
    }
}
