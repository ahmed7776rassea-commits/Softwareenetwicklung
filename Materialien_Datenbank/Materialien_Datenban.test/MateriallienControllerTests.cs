using Materialien_Datenbank.Server.Controllers;
using Materialien_Datenbank.Server.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace MaterialienDatenbank.Tests
{
    public class MateriallienControllerTests
    {
        private readonly MateriallienContext _context;
        private readonly MateriallienController _controller;
        private readonly Mock<ILogger<MateriallienController>> _logger;

        public MateriallienControllerTests()
        {
            var options = new DbContextOptionsBuilder<MateriallienContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;
            _context = new MateriallienContext(options);
            _logger = new Mock<ILogger<MateriallienController>>();
            _controller = new MateriallienController(_context, _logger.Object);
        }

        [Fact]
        public async Task GetMateriallien_ReturnsAllMaterials()
        {
            // Arrange
            _context.Materialliens.Add(new Materiallien { Name = "Material1" });
            _context.Materialliens.Add(new Materiallien { Name = "Material2" });
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetMateriallien();

            // Assert
            var actionResult = Assert.IsType<ActionResult<IEnumerable<Materiallien>>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var materials = Assert.IsType<List<Materiallien>>(okResult.Value);
            Assert.Equal(2, materials.Count);
        }

        [Fact]
        public async Task GetMateriallien_ReturnsNotFound_WhenMaterialDoesNotExist()
        {
            // Act
            var result = await _controller.GetMateriallien("NonExistingMaterial");

            // Assert
            Assert.IsType<NotFoundResult>(result.Result);
        }

        [Fact]
        public async Task PostMateriallien_AddsNewMaterial()
        {
            // Arrange
            var newMaterial = new Materiallien { Name = "NewMaterial" };

            // Act
            var result = await _controller.PostMateriallien(newMaterial);

            // Assert
            var actionResult = Assert.IsType<ActionResult<Materiallien>>(result);
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
            var addedMaterial = Assert.IsType<Materiallien>(createdAtActionResult.Value);
            Assert.Equal("NewMaterial", addedMaterial.Name);
        }

        [Fact]
        public async Task PutMateriallien_UpdatesMaterial()
        {
            // Arrange
            var existingMaterial = new Materiallien { Name = "ExistingMaterial" };
            _context.Materialliens.Add(existingMaterial);
            await _context.SaveChangesAsync();
            var updatedMaterial = new Materiallien { Name = "ExistingMaterial" };

            // Act
            var result = await _controller.PutMateriallien("ExistingMaterial", updatedMaterial);

            // Assert
            Assert.IsType<NoContentResult>(result);
            var materialInDb = await _context.Materialliens.FindAsync("ExistingMaterial");
            Assert.Equal("ExistingMaterial", materialInDb.Name);
        }

        [Fact]
        public async Task DeleteMateriallien_RemovesMaterial()
        {
            // Arrange
            var material = new Materiallien { Name = "MaterialToDelete" };
            _context.Materialliens.Add(material);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.DeleteMateriallien("MaterialToDelete");

            // Assert
            Assert.IsType<NoContentResult>(result);
            var materialInDb = await _context.Materialliens.FindAsync("MaterialToDelete");
            Assert.Null(materialInDb);
        }

        [Fact]
        public async Task CompareMateriallien_ReturnsComparisonResult()
        {
            // Arrange
            var material1 = new Materiallien { Name = "Material1" };
            var material2 = new Materiallien { Name = "Material2" };
            _context.Materialliens.Add(material1);
            _context.Materialliens.Add(material2);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.CompareMateriallien("Material1", "Material2");

            // Assert
            var actionResult = Assert.IsType<ActionResult<string>>(result);
            var okResult = Assert.IsType<OkObjectResult>(actionResult.Result);
            var comparisonResult = Assert.IsType<string>(okResult.Value);
            Assert.Equal("The materials are different: Material1 vs Material2", comparisonResult);
        }
    }
}
