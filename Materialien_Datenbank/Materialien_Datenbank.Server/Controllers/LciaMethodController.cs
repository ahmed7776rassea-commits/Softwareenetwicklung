using Materialien_Datenbank.Server.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Materialien_Datenbank.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LciaMethodController : ControllerBase
    {
        private readonly nachhaltigkeit_materialdatenbankContext _context;

        public LciaMethodController(nachhaltigkeit_materialdatenbankContext context)
        {
            _context = context;
        }

        // GET: api/LciaMethod
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LciaMethod>>> GetLciaMethods()
        {
            return await _context.LciaMethods.ToListAsync();
        }

        // GET: api/LciaMethod/5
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

        // POST: api/LciaMethod
        [HttpPost]
        public async Task<ActionResult<LciaMethod>> PostLciaMethod(LciaMethod lciaMethod)
        {
            _context.LciaMethods.Add(lciaMethod);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLciaMethod", new { id = lciaMethod.LCIAMethod_uuid_Ef31 }, lciaMethod);
        }

        // PUT: api/LciaMethod/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLciaMethod(string id, LciaMethod lciaMethod)
        {
            if (id != lciaMethod.LCIAMethod_uuid_Ef31)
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

        // DELETE: api/LciaMethod/5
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
            return _context.LciaMethods.Any(e => e.LCIAMethod_uuid_Ef31 == id);
        }
    }
}