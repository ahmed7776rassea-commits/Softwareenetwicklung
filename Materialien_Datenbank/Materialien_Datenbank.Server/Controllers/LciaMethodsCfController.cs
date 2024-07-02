using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using System.Collections.Generic;
using System.Linq;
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

        // GET: api/LciaMethodsCf/{FLOW_uuid}
        [HttpGet("{FLOW_uuid}")]
        public async Task<ActionResult<IEnumerable<LciaMethodCf>>> GetLciaMethodsCf(string FLOW_uuid)
        {
            var lciaMethodsCf = await _context.LciaMethodsCf
                .Include(l => l.LciaMethod)
                .Where(l => l.FLOW_uuid == FLOW_uuid)
                .ToListAsync();

            if (lciaMethodsCf == null || lciaMethodsCf.Count == 0)
            {
                return NotFound();
            }

            return Ok(lciaMethodsCf);
        }

        // GET: api/LciaMethodsCf
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LciaMethodCf>>> GetAllLciaMethodsCf()
        {
            var lciaMethodsCf = await _context.LciaMethodsCf.ToListAsync();
            return Ok(lciaMethodsCf);
        }
    }
}
