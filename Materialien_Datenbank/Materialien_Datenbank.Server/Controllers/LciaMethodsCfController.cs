using System.Collections.Generic;
using System.Linq; // Für LINQ-Abfragen wie Where, Any
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using Microsoft.Extensions.Logging;
using System;

namespace NachhaltigekitMaterialdatenbank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LciaMethodsCfController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<LciaMethodsCfController> _logger;

        public LciaMethodsCfController(ApplicationDbContext context, ILogger<LciaMethodsCfController> logger)
        {
            _context = context;
            _logger = logger;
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
            // Ensure FLOW_uuid and LCIAMethod_uuid_EF31 are not null
            if (string.IsNullOrEmpty(lciaMethodCf.FLOW_uuid) || string.IsNullOrEmpty(lciaMethodCf.LCIAMethod_uuid_EF31))
            {
                return BadRequest("FLOW_uuid and LCIAMethod_uuid_EF31 cannot be null.");
            }

            try
            {
                // Fetch Flow and LciaMethod entities
                var flow = await _context.Flows.FindAsync(lciaMethodCf.FLOW_uuid);
                var lciaMethod = await _context.LciaMethods.FindAsync(lciaMethodCf.LCIAMethod_uuid_EF31);

                if (flow == null)
                {
                    return BadRequest("Invalid FLOW_uuid.");
                }

                if (lciaMethod == null)
                {
                    return BadRequest("Invalid LCIAMethod_uuid_EF31.");
                }

                // Set the FLOW_name and LCIAMethod_name properties
                lciaMethodCf.FLOW_name = flow.FLOW_name;
                lciaMethodCf.LCIAMethod_name = lciaMethod.LCIAMethod_name;

                _context.LciaMethodsCf.Add(lciaMethodCf);
                await _context.SaveChangesAsync();

                return CreatedAtAction("GetLciaMethodCf", new { flowUuid = lciaMethodCf.FLOW_uuid, lciaMethodUuid = lciaMethodCf.LCIAMethod_uuid_EF31 }, lciaMethodCf);
            }
            catch (Exception ex)
            {
                // Log the detailed error
                _logger.LogError(ex, "An error occurred while saving the LCIA Method CF");

                // Return a generic error message
                return StatusCode(500, "An internal server error occurred. Please try again later.");
            }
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
