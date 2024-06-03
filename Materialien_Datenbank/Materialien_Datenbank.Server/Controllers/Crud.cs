using Materialien_Datenbank.Server.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq; // Importiere das System.Linq-Namespace für LINQ-Abfragen
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Materialien_Datenbank.Server.Controllers
{
    public class Crud
    {
        private readonly MateriallienContext _context;

        public Crud(MateriallienContext context)
        {
            _context = context;
        }

        // Methode zum Abrufen von Materialien basierend auf einem Suchkriterium
        public async Task<List<Materiallien>> SearchAsync(string searchTerm)
        {
            // Verwende LINQ-Abfrage, um nach Materialien zu suchen, die das Suchkriterium enthalten
            var materials = await _context.Materialliens
                .Where(m => m.Name.Contains(searchTerm)) // Beispiel: Suche nach Materialnamen
                .ToListAsync();

            return materials;
        }

        // CRUD-Methoden

        public async Task<Materiallien?> GetByIdAsync(int id)
        {
            return await _context.Materialliens.FindAsync(id);
        }

        public async Task<List<Materiallien>> GetAllAsync()
        {
            return await _context.Materialliens.ToListAsync();
        }

        public async Task AddAsync(Materiallien material)
        {
            _context.Materialliens.Add(material);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Materiallien material)
        {
            _context.Materialliens.Update(material);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var material = await _context.Materialliens.FindAsync(id);
            if (material != null)
            {
                _context.Materialliens.Remove(material);
                await _context.SaveChangesAsync();
            }
        }
    }
}