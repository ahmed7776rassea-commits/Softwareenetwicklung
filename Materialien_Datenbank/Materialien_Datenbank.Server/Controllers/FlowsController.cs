using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using System;
using System.Collections.Generic;
using System.Linq; // Hinzufügen dieser Direktive
using System.Threading.Tasks;

namespace NachhaltigekitMaterialdatenbank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlowsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<FlowsController> _logger;

        public FlowsController(ApplicationDbContext context, ILogger<FlowsController> logger)
        {
            _context = context;
            _logger = logger;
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
                _logger.LogError($"Error fetching flows: {ex.Message}");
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
                    _logger.LogWarning($"Flow with ID {id} not found.");
                    return NotFound();
                }
                return Ok(flow);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error fetching flow: {ex.Message}");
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
                _logger.LogError($"Error creating flow: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        // PUT: api/flows/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFlow(string id, [FromBody] Flow flow)
        {
            try
            {
                if (id != flow.FLOW_uuid)
                {
                    return BadRequest();
                }

                _context.Entry(flow).State = EntityState.Modified;

                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FlowExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating flow: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        // DELETE: api/flows/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlow(string id)
        {
            try
            {
                var flow = await _context.Flows.FindAsync(id);
                if (flow == null)
                {
                    return NotFound();
                }

                _context.Flows.Remove(flow);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting flow: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }

        private bool FlowExists(string id)
        {
            return _context.Flows.Any(e => e.FLOW_uuid == id);
        }
    }
}
