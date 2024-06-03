using Materialien_Datenbank.Server.Model;
using Microsoft.EntityFrameworkCore;

namespace Materialien_Datenbank.Server.Controllers
{
    public class Crud
    {
        private readonly MateriallienContext _context;

        public Crud(MateriallienContext context)
        {
            _context = context;
        }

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
