using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using System.Collections.Generic;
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

        // GET: api/LciaMethods/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<LciaMethod>> GetLciaMethod(string id)
        {
            var lciaMethod = await _context.LciaMethods.FindAsync(id);

            if (lciaMethod == null)
            {
                return NotFound();
            }

            return Ok(lciaMethod);
        }

        // GET: api/LciaMethods
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LciaMethod>>> GetLciaMethods()
        {
            var lciaMethods = await _context.LciaMethods.ToListAsync();
            return Ok(lciaMethods);
        }
    }
}
