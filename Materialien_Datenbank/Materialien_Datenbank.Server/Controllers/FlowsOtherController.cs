using Materialien_Datenbank.Server.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Materialien_Datenbank.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlowsOtherController : ControllerBase
    {
        private readonly nachhaltigkeit_materialdatenbankContext _context;

        public FlowsOtherController(nachhaltigkeit_materialdatenbankContext context)
        {
            _context = context;
        }

        // GET: api/FlowsOther
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FlowsOther>>> GetFlowsOthers()
        {
            return await _context.FlowsOthers.ToListAsync();
        }

        // GET: api/FlowsOther/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FlowsOther>> GetFlowsOther(string id)
        {
            var flowsOther = await _context.FlowsOthers.FindAsync(id);

            if (flowsOther == null)
            {
                return NotFound();
            }

            return flowsOther;
        }

        // POST: api/FlowsOther
        [HttpPost]
        public async Task<ActionResult<FlowsOther>> PostFlowsOther(FlowsOther flowsOther)
        {
            _context.FlowsOthers.Add(flowsOther);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFlowsOther", new { id = flowsOther.Flowuuid }, flowsOther);
        }

        // PUT: api/FlowsOther/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFlowsOther(string id, FlowsOther flowsOther)
        {
            if (id != flowsOther.Flowuuid)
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

        // DELETE: api/FlowsOther/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlowsOther(string id)
        {
            var flowsOther = await _context.FlowsOthers.FindAsync(id);
            if (flowsOther == null)
            {
                return NotFound();
            }

            _context.FlowsOthers.Remove(flowsOther);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FlowsOtherExists(string id)
        {
            return _context.FlowsOthers.Any(e => e.Flowuuid == id);
        }
    }
}