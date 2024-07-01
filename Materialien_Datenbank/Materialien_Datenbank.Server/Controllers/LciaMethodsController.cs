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
    public class LciaMethodsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LciaMethodsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LciaMethod>>> GetLciaMethods()
        {
            try
            {
                var lciaMethods = await _context.LciaMethods.ToListAsync();
                return Ok(lciaMethods);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching LCIA methods: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LciaMethod>> GetLciaMethod(string id)
        {
            try
            {
                var lciaMethod = await _context.LciaMethods.FindAsync(id);
                if (lciaMethod == null)
                {
                    Console.WriteLine($"LCIA method with ID {id} not found.");
                    return NotFound();
                }
                return Ok(lciaMethod);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching LCIA method: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<LciaMethod>> CreateLciaMethod([FromBody] LciaMethod lciaMethod)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    lciaMethod.LciaMethodUuidEf31 = Guid.NewGuid().ToString();
                    _context.LciaMethods.Add(lciaMethod);
                    await _context.SaveChangesAsync();
                    return CreatedAtAction(nameof(GetLciaMethod), new { id = lciaMethod.LciaMethodUuidEf31 }, lciaMethod);
                }
                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating LCIA method: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
