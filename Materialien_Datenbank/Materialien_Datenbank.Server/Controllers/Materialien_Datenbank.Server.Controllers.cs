//using Materialien_Datenbank.Server.Model;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace Materialien_Datenbank.Server.Controllers
//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class MateriallienController : ControllerBase
//    {
//        private readonly MateriallienContext _context;
//        private readonly ILogger<MateriallienController> _logger;

//        public MateriallienController(MateriallienContext context, ILogger<MateriallienController> logger)
//        {
//            _context = context;
//            _logger = logger;
//        }

//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<Materiallien>>> GetMateriallien()
//        {
//            _logger.LogInformation("GET /api/Materiallien called");
//            return await _context.Materialliens.ToListAsync();
//        }

//        [HttpGet("{name}")]
//        public async Task<ActionResult<Materiallien>> GetMateriallien(string name)
//        {
//            _logger.LogInformation("GET /api/Materiallien/{name} called", name);
//            var material = await _context.Materialliens.FindAsync(name);

//            if (material == null)
//            {
//                _logger.LogWarning("Material with name {name} not found", name);
//                return NotFound();
//            }

//            return material;
//        }

//        [HttpPost]
//        public async Task<ActionResult<Materiallien>> PostMateriallien(Materiallien material)
//        {
//            _logger.LogInformation("POST /api/Materiallien called with name {name}", material.Name);
//            _context.Materialliens.Add(material);
//            await _context.SaveChangesAsync();

//            _logger.LogInformation("Material with name {name} added successfully", material.Name);
//            return CreatedAtAction(nameof(GetMateriallien), new { name = material.Name }, material);
//        }

//        [HttpPut("{name}")]
//        public async Task<IActionResult> PutMateriallien(string name, Materiallien material)
//        {
//            _logger.LogInformation("PUT /api/Materiallien/{name} called", name);
//            if (name != material.Name)
//            {
//                _logger.LogWarning("Name mismatch: {name} != {materialName}", name, material.Name);
//                return BadRequest();
//            }

//            _context.Entry(material).State = EntityState.Modified;

//            try
//            {
//                await _context.SaveChangesAsync();
//            }
//            catch (DbUpdateConcurrencyException)
//            {
//                if (!MateriallienExists(name))
//                {
//                    _logger.LogWarning("Material with name {name} not found during PUT", name);
//                    return NotFound();
//                }
//                else
//                {
//                    _logger.LogError("Concurrency exception during PUT for name {name}", name);
//                    throw;
//                }
//            }

//            _logger.LogInformation("Material with name {name} updated successfully", name);
//            return NoContent();
//        }

//        [HttpDelete("{name}")]
//        public async Task<IActionResult> DeleteMateriallien(string name)
//        {
//            _logger.LogInformation("DELETE /api/Materiallien/{name} called", name);
//            var material = await _context.Materialliens.FindAsync(name);
//            if (material == null)
//            {
//                _logger.LogWarning("Material with name {name} not found during DELETE", name);
//                return NotFound();
//            }

//            _context.Materialliens.Remove(material);
//            await _context.SaveChangesAsync();

//            _logger.LogInformation("Material with name {name} deleted successfully", name);
//            return NoContent();
//        }

//        [HttpGet("compare/{name1}/{name2}")]
//        public async Task<ActionResult<string>> CompareMateriallien(string name1, string name2)
//        {
//            _logger.LogInformation("GET /api/Materiallien/compare/{name1}/{name2} called", name1, name2);

//            var material1 = await _context.Materialliens.FindAsync(name1);
//            var material2 = await _context.Materialliens.FindAsync(name2);

//            if (material1 == null || material2 == null)
//            {
//                _logger.LogWarning("One or both materials not found: {name1}, {name2}", name1, name2);
//                return NotFound("One or both materials not found.");
//            }

//            if (material1.Name == material2.Name)
//            {
//                return Ok("The materials are identical.");
//            }
//            else
//            {
//                return Ok($"The materials are different: {material1.Name} vs {material2.Name}");
//            }
//        }

//        private bool MateriallienExists(string name)
//        {
//            return _context.Materialliens.Any(e => e.Name == name);
//        }
//    }
//}
