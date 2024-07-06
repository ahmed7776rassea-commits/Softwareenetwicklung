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
    public class LciaMethodsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LciaMethodsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/LciaMethods
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LciaMethod>>> GetLciaMethods()
        {
            return await _context.LciaMethods.ToListAsync();
        }

        // GET: api/LciaMethods/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LciaMethod>> GetLciaMethod(string id)
        {
            var lciaMethod = await _context.LciaMethods.FindAsync(id);

            if (lciaMethod == null)
            {
                return NotFound();
            }

            return lciaMethod;
        }

        // PUT: api/LciaMethods/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLciaMethod(string id, LciaMethod lciaMethod)
        {
            if (id != lciaMethod.LCIAMethod_uuid_EF31)
            {
                return BadRequest();
            }

            _context.Entry(lciaMethod).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LciaMethodExists(id))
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

        // POST: api/LciaMethods
        [HttpPost]
        public async Task<ActionResult<LciaMethod>> PostLciaMethod(LciaMethod lciaMethod)
        {
            _context.LciaMethods.Add(lciaMethod);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLciaMethod", new { id = lciaMethod.LCIAMethod_uuid_EF31 }, lciaMethod);
        }

        // DELETE: api/LciaMethods/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLciaMethod(string id)
        {
            var lciaMethod = await _context.LciaMethods.FindAsync(id);
            if (lciaMethod == null)
            {
                return NotFound();
            }

            _context.LciaMethods.Remove(lciaMethod);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LciaMethodExists(string id)
        {
            return _context.LciaMethods.Any(e => e.LCIAMethod_uuid_EF31 == id);
        }
    }
}
