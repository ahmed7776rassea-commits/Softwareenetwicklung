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
    public class UnitGroupsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public UnitGroupsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UnitGroup>>> GetUnitGroups()
        {
            try
            {
                var unitGroups = await _context.UnitGroups.ToListAsync();
                return Ok(unitGroups);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching unit groups: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UnitGroup>> GetUnitGroup(string id)
        {
            try
            {
                var unitGroup = await _context.UnitGroups.FindAsync(id);
                if (unitGroup == null)
                {
                    Console.WriteLine($"Unit group with ID {id} not found.");
                    return NotFound();
                }
                return Ok(unitGroup);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching unit group: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<UnitGroup>> CreateUnitGroup([FromBody] UnitGroup unitGroup)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    unitGroup.UUID = Guid.NewGuid().ToString();
                    _context.UnitGroups.Add(unitGroup);
                    await _context.SaveChangesAsync();
                    return CreatedAtAction(nameof(GetUnitGroup), new { id = unitGroup.UUID }, unitGroup);
                }
                return BadRequest(ModelState);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating unit group: " + ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
