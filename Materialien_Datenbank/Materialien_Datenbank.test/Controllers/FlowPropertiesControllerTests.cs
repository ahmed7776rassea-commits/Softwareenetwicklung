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

public class FlowPropertiesControllerTests
{
    private readonly FlowPropertiesController _controller;
    private readonly ApplicationDbContext _context;

    public FlowPropertiesControllerTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: "TestDatabase_" + Guid.NewGuid())
            .Options;

        _context = new ApplicationDbContext(options);
        _controller = new FlowPropertiesController(_context);
    }

    private FlowProperty CreateFlowProperty(string id)
    {
        return new FlowProperty
        {
            UUID = id,
            // Weitere Eigenschaften hinzufügen, wenn nötig
        };
    }

    [Fact]
    public async Task GetFlowProperties_ReturnsAllFlowProperties()
    {
        var flowProperties = new List<FlowProperty>
        {
            CreateFlowProperty("1"),
            CreateFlowProperty("2"),
            CreateFlowProperty("3")
        };

        _context.FlowProperties.AddRange(flowProperties);
        await _context.SaveChangesAsync();

        var result = await _controller.GetFlowProperties();

        var actionResult = Assert.IsType<ActionResult<IEnumerable<FlowProperty>>>(result);
        var model = Assert.IsAssignableFrom<IEnumerable<FlowProperty>>(actionResult.Value);
        Assert.Equal(3, model.Count());
    }

    [Fact]
    public async Task GetFlowProperty_ReturnsFlowProperty()
    {
        var flowProperty = CreateFlowProperty("1");
        _context.FlowProperties.Add(flowProperty);
        await _context.SaveChangesAsync();

        var result = await _controller.GetFlowProperty("1");

        var actionResult = Assert.IsType<ActionResult<FlowProperty>>(result);
        var model = Assert.IsType<FlowProperty>(actionResult.Value);
        Assert.Equal("1", model.UUID);
    }

    [Fact]
    public async Task GetFlowProperty_ReturnsNotFound_WhenFlowPropertyNotExists()
    {
        var result = await _controller.GetFlowProperty("non-existing-id");

        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task PostFlowProperty_CreatesFlowProperty()
    {
        var flowProperty = CreateFlowProperty("1");

        var result = await _controller.PostFlowProperty(flowProperty);

        var actionResult = Assert.IsType<ActionResult<FlowProperty>>(result);
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(actionResult.Result);
        var model = Assert.IsType<FlowProperty>(createdAtActionResult.Value);
        Assert.Equal("1", model.UUID);
    }

    [Fact]
    public async Task PutFlowProperty_ReturnsBadRequest_WhenIdMismatch()
    {
        var flowProperty = CreateFlowProperty("1");

        var result = await _controller.PutFlowProperty("2", flowProperty);

        Assert.IsType<BadRequestResult>(result);
    }

    [Fact]
    public async Task DeleteFlowProperty_DeletesFlowProperty()
    {
        var flowProperty = CreateFlowProperty("1");
        _context.FlowProperties.Add(flowProperty);
        await _context.SaveChangesAsync();

        var result = await _controller.DeleteFlowProperty("1");

        Assert.IsType<NoContentResult>(result);
        var dbFlowProperty = await _context.FlowProperties.FindAsync("1");
        Assert.Null(dbFlowProperty);
    }

    [Fact]
    public async Task DeleteFlowProperty_ReturnsNotFound_WhenFlowPropertyNotExists()
    {
        var result = await _controller.DeleteFlowProperty("non-existing-id");

        Assert.IsType<NotFoundResult>(result);
    }
}
