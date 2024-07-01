using Materialien_Datenbank.Server.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Materialien_Datenbank.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Lciamethod_cfController : ControllerBase
    {
        private readonly nachhaltigkeit_materialdatenbankContext _context;

        public Lciamethod_cfController(nachhaltigkeit_materialdatenbankContext context)
        {
            _context = context;
        }

        // GET: api/Lciamethod_cf
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Lciamethod_cf>>> GetLciamethodCfs()
        {
            return await _context.LciamethodCfs.ToListAsync();
        }

        // GET: api/Lciamethod_cf/5
        [HttpGet("{flowId}/{methodId}")]
        public async Task<ActionResult<Lciamethod_cf>> GetLciamethod_cf(string flowId, string methodId)
        {
            var lciamethod_cf = await _context.LciamethodCfs.FindAsync(flowId, methodId);

            if (lciamethod_cf == null)
            {
                return NotFound();
            }

            return lciamethod_cf;
        }

        // POST: api/Lciamethod_cf
        [HttpPost]
        public async Task<ActionResult<Lciamethod_cf>> PostLciamethod_cf(Lciamethod_cf lciamethod_cf)
        {
            _context.LciamethodCfs.Add(lciamethod_cf);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLciamethod_cf", new { flowId = lciamethod_cf.Flow_uuid, methodId = lciamethod_cf.Lciamethod_uuid_EF31 }, lciamethod_cf);
        }

        // PUT: api/Lciamethod_cf/5
        [HttpPut("{flowId}/{methodId}")]
        public async Task<IActionResult> PutLciamethod_cf(string flowId, string methodId, Lciamethod_cf lciamethod_cf)
        {
            if (flowId != lciamethod_cf.Flow_uuid || methodId != lciamethod_cf.Lciamethod_uuid_EF31)
            {
                return BadRequest();
            }

            _context.Entry(lciamethod_cf).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Lciamethod_cfExists(flowId, methodId))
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

        // DELETE: api/Lciamethod_cf/5
        [HttpDelete("{flowId}/{methodId}")]
        public async Task<IActionResult> DeleteLciamethod_cf(string flowId, string methodId)
        {
            var lciamethod_cf = await _context.LciamethodCfs.FindAsync(flowId, methodId);
            if (lciamethod_cf == null)
            {
                return NotFound();
            }

            _context.LciamethodCfs.Remove(lciamethod_cf);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Lciamethod_cfExists(string flowId, string methodId)
        {
            return _context.LciamethodCfs.Any(e => e.Flow_uuid == flowId && e.Lciamethod_uuid_EF31 == methodId);
        }
    }
}