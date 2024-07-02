using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NachhaltigekitMaterialdatenbank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlowsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FlowsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/flows
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Flow>>> GetFlows()
        {
            try
            {
                var flows = await _context.Flows.ToListAsync();
                return Ok(flows);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching flows: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        // GET: api/flows/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Flow>> GetFlow(string id)
        {
            try
            {
                var flow = await _context.Flows.FindAsync(id);
                if (flow == null)
                {
                    Console.WriteLine($"Flow with ID {id} not found.");
                    return NotFound();
                }
                return Ok(flow);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching flow: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        // POST: api/flows
        [HttpPost]
        public async Task<ActionResult<Flow>> CreateFlow([FromBody] Flow flow)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    flow.FLOW_uuid = Guid.NewGuid().ToString();
                    _context.Flows.Add(flow);
                    await _context.SaveChangesAsync();
                    return CreatedAtAction(nameof(GetFlow), new { id = flow.FLOW_uuid }, flow);
                }
                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating flow: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
