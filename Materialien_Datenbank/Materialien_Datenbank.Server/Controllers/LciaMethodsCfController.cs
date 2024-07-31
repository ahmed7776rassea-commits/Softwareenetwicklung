using System.Linq; // Für LINQ-Abfragen wie Where, Any
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NachhaltigekitMaterialdatenbank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LciaMethodsCfController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LciaMethodsCfController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/LciaMethodsCf
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LciaMethodCf>>> GetLciaMethodsCf()
        {
            return await _context.LciaMethodsCf.ToListAsync();
        }

        // GET: api/LciaMethodsCf/ByFlow/{flowUuid}
        [HttpGet("ByFlow/{flowUuid}")]
        public async Task<ActionResult<IEnumerable<LciaMethodCf>>> GetLciaMethodsCfByFlow(string flowUuid)
        {
            if (string.IsNullOrEmpty(flowUuid))
            {
                return BadRequest("FLOW_uuid is required.");
            }

            var lciaMethodCfs = await _context.LciaMethodsCf
                .Where(l => l.FLOW_uuid == flowUuid)
                .ToListAsync();

            if (lciaMethodCfs == null || !lciaMethodCfs.Any())
            {
                return NotFound();
            }

            return Ok(lciaMethodCfs);
        }

        // GET: api/LciaMethodsCf/{flowUuid}/{lciaMethodUuid}
        [HttpGet("{flowUuid}/{lciaMethodUuid}")]
        public async Task<ActionResult<LciaMethodCf>> GetLciaMethodCf(string flowUuid, string lciaMethodUuid)
        {
            var lciaMethodCf = await _context.LciaMethodsCf
                .Where(l => l.FLOW_uuid == flowUuid && l.LCIAMethod_uuid_EF31 == lciaMethodUuid)
                .FirstOrDefaultAsync();

            if (lciaMethodCf == null)
            {
                return NotFound();
            }

            return lciaMethodCf;
        }

        // PUT: api/LciaMethodsCf/{flowUuid}/{lciaMethodUuid}
        [HttpPut("{flowUuid}/{lciaMethodUuid}")]
        public async Task<IActionResult> PutLciaMethodCf(string flowUuid, string lciaMethodUuid, LciaMethodCf lciaMethodCf)
        {
            if (flowUuid != lciaMethodCf.FLOW_uuid || lciaMethodUuid != lciaMethodCf.LCIAMethod_uuid_EF31)
            {
                return BadRequest();
            }

            _context.Entry(lciaMethodCf).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LciaMethodCfExists(flowUuid, lciaMethodUuid))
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

        // POST: api/LciaMethodsCf
        [HttpPost]
        public async Task<ActionResult<LciaMethodCf>> PostLciaMethodCf(LciaMethodCf lciaMethodCf)
        {
            // Ensure FLOW_uuid is not null
            if (string.IsNullOrEmpty(lciaMethodCf.FLOW_uuid))
            {
                return BadRequest("FLOW_uuid cannot be null.");
            }

            _context.LciaMethodsCf.Add(lciaMethodCf);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLciaMethodCf", new { flowUuid = lciaMethodCf.FLOW_uuid, lciaMethodUuid = lciaMethodCf.LCIAMethod_uuid_EF31 }, lciaMethodCf);
        }

        // DELETE: api/LciaMethodsCf/{flowUuid}/{lciaMethodUuid}
        [HttpDelete("{flowUuid}/{lciaMethodUuid}")]
        public async Task<IActionResult> DeleteLciaMethodCf(string flowUuid, string lciaMethodUuid)
        {
            var lciaMethodCf = await _context.LciaMethodsCf
                .Where(l => l.FLOW_uuid == flowUuid && l.LCIAMethod_uuid_EF31 == lciaMethodUuid)
                .FirstOrDefaultAsync();
            if (lciaMethodCf == null)
            {
                return NotFound();
            }

            _context.LciaMethodsCf.Remove(lciaMethodCf);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LciaMethodCfExists(string flowUuid, string lciaMethodUuid)
        {
            return _context.LciaMethodsCf.Any(e => e.FLOW_uuid == flowUuid && e.LCIAMethod_uuid_EF31 == lciaMethodUuid);
        }
    }
}
