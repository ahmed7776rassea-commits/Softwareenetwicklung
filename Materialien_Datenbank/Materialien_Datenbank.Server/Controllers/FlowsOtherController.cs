using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using System.Collections.Generic;
using System.Linq; // Hinzufügen dieser Direktive
using System.Threading.Tasks;

namespace NachhaltigekitMaterialdatenbank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlowsOtherController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FlowsOtherController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/FlowsOther
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FlowsOther>>> GetFlowsOther()
        {
            return await _context.FlowsOther.ToListAsync();
        }

        // GET: api/FlowsOther/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FlowsOther>> GetFlowsOther(string id)
        {
            var flowsOther = await _context.FlowsOther.FindAsync(id);

            if (flowsOther == null)
            {
                return NotFound();
            }

            return flowsOther;
        }

        // PUT: api/FlowsOther/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFlowsOther(string id, FlowsOther flowsOther)
        {
            if (id != flowsOther.FLOW_uuid)
            {
                return BadRequest();
            }

            _context.Entry(flowsOther).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FlowsOtherExists(id))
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

        // POST: api/FlowsOther
        [HttpPost]
        public async Task<ActionResult<FlowsOther>> PostFlowsOther(FlowsOther flowsOther)
        {
            _context.FlowsOther.Add(flowsOther);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFlowsOther", new { id = flowsOther.FLOW_uuid }, flowsOther);
        }

        // DELETE: api/FlowsOther/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlowsOther(string id)
        {
            var flowsOther = await _context.FlowsOther.FindAsync(id);
            if (flowsOther == null)
            {
                return NotFound();
            }

            _context.FlowsOther.Remove(flowsOther);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FlowsOtherExists(string id)
        {
            return _context.FlowsOther.Any(e => e.FLOW_uuid == id);
        }
    }
}
