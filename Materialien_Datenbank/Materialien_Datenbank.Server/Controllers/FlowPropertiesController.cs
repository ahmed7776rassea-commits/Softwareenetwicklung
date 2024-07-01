using Materialien_Datenbank.Server.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Materialien_Datenbank.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FlowPropertiesController : ControllerBase
    {
        private readonly nachhaltigkeit_materialdatenbankContext _context;

        public FlowPropertiesController(nachhaltigkeit_materialdatenbankContext context)
        {
            _context = context;
        }

        // GET: api/FlowProperties
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FlowProperties>>> GetFlowProperties()
        {
            return await _context.FlowProperties.ToListAsync();
        }

        // GET: api/FlowProperties/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FlowProperties>> GetFlowProperties(string id)
        {
            var flowProperties = await _context.FlowProperties.FindAsync(id);

            if (flowProperties == null)
            {
                return NotFound();
            }

            return flowProperties;
        }

        // POST: api/FlowProperties
        [HttpPost]
        public async Task<ActionResult<FlowProperties>> PostFlowProperties(FlowProperties flowProperties)
        {
            _context.FlowProperties.Add(flowProperties);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFlowProperties", new { id = flowProperties.UUID }, flowProperties);
        }

        // PUT: api/FlowProperties/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFlowProperties(string id, FlowProperties flowProperties)
        {
            if (id != flowProperties.UUID)
            {
                return BadRequest();
            }

            _context.Entry(flowProperties).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FlowPropertiesExists(id))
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

        // DELETE: api/FlowProperties/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlowProperties(string id)
        {
            var flowProperties = await _context.FlowProperties.FindAsync(id);
            if (flowProperties == null)
            {
                return NotFound();
            }

            _context.FlowProperties.Remove(flowProperties);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FlowPropertiesExists(string id)
        {
            return _context.FlowProperties.Any(e => e.UUID == id);
        }
    }
}