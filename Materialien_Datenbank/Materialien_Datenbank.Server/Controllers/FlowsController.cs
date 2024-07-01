using Materialien_Datenbank.Server.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Materialien_Datenbank.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlowsController : ControllerBase
    {
        private readonly nachhaltigkeit_materialdatenbankContext _context;

        public FlowsController(nachhaltigkeit_materialdatenbankContext context)
        {
            _context = context;
        }

        // GET: api/Flows
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Flows>>> GetFlows()
        {
            return await _context.Flows.ToListAsync();
        }

        // GET: api/Flows/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Flows>> GetFlows(string id)
        {
            var flows = await _context.Flows.FindAsync(id);

            if (flows == null)
            {
                return NotFound();
            }

            return flows;
        }

        // POST: api/Flows
        [HttpPost]
        public async Task<ActionResult<Flows>> PostFlows(Flows flows)
        {
            _context.Flows.Add(flows);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFlows", new { id = flows.FLOW_uuid }, flows);
        }

        // PUT: api/Flows/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFlows(string id, Flows flows)
        {
            if (id != flows.FLOW_uuid)
            {
                return BadRequest();
            }

            _context.Entry(flows).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FlowsExists(id))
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

        // DELETE: api/Flows/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlows(string id)
        {
            var flows = await _context.Flows.FindAsync(id);
            if (flows == null)
            {
                return NotFound();
            }

            _context.Flows.Remove(flows);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FlowsExists(string id)
        {
            return _context.Flows.Any(e => e.FLOW_uuid == id);
        }
    }
}