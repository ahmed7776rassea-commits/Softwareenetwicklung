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
    public class FlowOthersController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FlowOthersController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FlowOther>>> GetFlowsOther()
        {
            try
            {
                var flowsOther = await _context.FlowsOther.ToListAsync();
                return Ok(flowsOther);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching other flows: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FlowOther>> GetFlowOther(string id)
        {
            try
            {
                var flowOther = await _context.FlowsOther.FindAsync(id);
                if (flowOther == null)
                {
                    Console.WriteLine($"Other flow with ID {id} not found.");
                    return NotFound();
                }
                return Ok(flowOther);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching other flow: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<FlowOther>> CreateFlowOther([FromBody] FlowOther flowOther)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    flowOther.FlowUuid = Guid.NewGuid().ToString();
                    _context.FlowsOther.Add(flowOther);
                    await _context.SaveChangesAsync();
                    return CreatedAtAction(nameof(GetFlowOther), new { id = flowOther.FlowUuid }, flowOther);
                }
                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating other flow: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
