using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NachhaltigkeitMaterialdatenbank.Data;
using NachhaltigkeitMaterialdatenbank.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NachhaltigkeitMaterialdatenbank.Controllers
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LciaMethodCf>>> GetLciaMethodsCf()
        {
            try
            {
                var lciaMethodsCf = await _context.LciaMethodsCf.ToListAsync();
                return Ok(lciaMethodsCf);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching LCIA methods CF: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LciaMethodCf>> GetLciaMethodCf(string id)
        {
            try
            {
                var lciaMethodCf = await _context.LciaMethodsCf.FindAsync(id);
                if (lciaMethodCf == null)
                {
                    Console.WriteLine($"LCIA method CF with ID {id} not found.");
                    return NotFound();
                }
                return Ok(lciaMethodCf);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching LCIA method CF: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<LciaMethodCf>> CreateLciaMethodCf([FromBody] LciaMethodCf lciaMethodCf)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    _context.LciaMethodsCf.Add(lciaMethodCf);
                    await _context.SaveChangesAsync();
                    return CreatedAtAction(nameof(GetLciaMethodCf), new { id = lciaMethodCf.FlowUuid }, lciaMethodCf);
                }
                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating LCIA method CF: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
