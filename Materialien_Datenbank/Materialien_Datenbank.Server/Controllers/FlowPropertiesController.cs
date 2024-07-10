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
    public class FlowPropertiesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public FlowPropertiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/FlowProperties
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FlowProperty>>> GetFlowProperties()
        {
            return await _context.FlowProperties.ToListAsync();
        }

        // GET: api/FlowProperties/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FlowProperty>> GetFlowProperty(string id)
        {
            var flowProperty = await _context.FlowProperties.FindAsync(id);

            if (flowProperty == null)
            {
                return NotFound();
            }

            return flowProperty;
        }

        // PUT: api/FlowProperties/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutFlowProperty(string id, FlowProperty flowProperty)
        {
            if (id != flowProperty.UUID)
            {
                return BadRequest();
            }

            _context.Entry(flowProperty).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FlowPropertyExists(id))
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

        // POST: api/FlowProperties
        [HttpPost]
        public async Task<ActionResult<FlowProperty>> PostFlowProperty(FlowProperty flowProperty)
        {
            _context.FlowProperties.Add(flowProperty);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetFlowProperty", new { id = flowProperty.UUID }, flowProperty);
        }

        // DELETE: api/FlowProperties/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFlowProperty(string id)
        {
            var flowProperty = await _context.FlowProperties.FindAsync(id);
            if (flowProperty == null)
            {
                return NotFound();
            }

            _context.FlowProperties.Remove(flowProperty);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool FlowPropertyExists(string id)
        {
            return _context.FlowProperties.Any(e => e.UUID == id);
        }
    }
}
