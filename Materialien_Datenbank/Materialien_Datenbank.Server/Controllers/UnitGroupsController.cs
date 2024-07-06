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
    public class UnitGroupsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UnitGroupsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/UnitGroups
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UnitGroup>>> GetUnitGroups()
        {
            return await _context.UnitGroups.ToListAsync();
        }

        // GET: api/UnitGroups/5
        [HttpGet("{id}")]
        public async Task<ActionResult<UnitGroup>> GetUnitGroup(string id)
        {
            var unitGroup = await _context.UnitGroups.FindAsync(id);

            if (unitGroup == null)
            {
                return NotFound();
            }

            return unitGroup;
        }

        // PUT: api/UnitGroups/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUnitGroup(string id, UnitGroup unitGroup)
        {
            if (id != unitGroup.UUID)
            {
                return BadRequest();
            }

            _context.Entry(unitGroup).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UnitGroupExists(id))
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

        // POST: api/UnitGroups
        [HttpPost]
        public async Task<ActionResult<UnitGroup>> PostUnitGroup(UnitGroup unitGroup)
        {
            _context.UnitGroups.Add(unitGroup);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUnitGroup", new { id = unitGroup.UUID }, unitGroup);
        }

        // DELETE: api/UnitGroups/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUnitGroup(string id)
        {
            var unitGroup = await _context.UnitGroups.FindAsync(id);
            if (unitGroup == null)
            {
                return NotFound();
            }

            _context.UnitGroups.Remove(unitGroup);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UnitGroupExists(string id)
        {
            return _context.UnitGroups.Any(e => e.UUID == id);
        }
    }
}
