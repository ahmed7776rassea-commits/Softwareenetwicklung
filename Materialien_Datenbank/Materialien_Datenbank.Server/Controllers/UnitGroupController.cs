using Materialien_Datenbank.Server.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Materialien_Datenbank.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UnitGroupController : ControllerBase
    {
        private readonly nachhaltigkeit_materialdatenbankContext _context;

        public UnitGroupController(nachhaltigkeit_materialdatenbankContext context)
        {
            _context = context;
        }

        // GET: api/UnitGroup
        [HttpGet]
        public async Task<ActionResult<IEnumerable<UnitGroup>>> GetUnitGroups()
        {
            return await _context.UnitGroups.ToListAsync();
        }

        // GET: api/UnitGroup/5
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

        // POST: api/UnitGroup
        [HttpPost]
        public async Task<ActionResult<UnitGroup>> PostUnitGroup(UnitGroup unitGroup)
        {
            _context.UnitGroups.Add(unitGroup);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUnitGroup", new { id = unitGroup.UUID }, unitGroup);
        }

        // PUT: api/UnitGroup/5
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

        // DELETE: api/UnitGroup/5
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