using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NachhaltigkeitMaterialdatenbank.Data;
using NachhaltigkeitMaterialdatenbank.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NachhaltigkeitMaterialdatenbank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlowPropertiesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FlowPropertiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FlowProperty>>> GetFlowProperties()
        {
            try
            {
                var flowProperties = await _context.FlowProperties.ToListAsync();
                return Ok(flowProperties);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching flow properties: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FlowProperty>> GetFlowProperty(string id)
        {
            try
            {
                var flowProperty = await _context.FlowProperties.FindAsync(id);
                if (flowProperty == null)
                {
                    Console.WriteLine($"Flow property with ID {id} not found.");
                    return NotFound();
                }
                return Ok(flowProperty);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching flow property: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<FlowProperty>> CreateFlowProperty([FromBody] FlowProperty flowProperty)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    flowProperty.UUID = Guid.NewGuid().ToString();
                    _context.FlowProperties.Add(flowProperty);
                    await _context.SaveChangesAsync();
                    return CreatedAtAction(nameof(GetFlowProperty), new { id = flowProperty.UUID }, flowProperty);
                }
                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating flow property: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
