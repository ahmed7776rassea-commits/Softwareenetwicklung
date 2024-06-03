using Microsoft.EntityFrameworkCore;

namespace Materialien_Datenbank.Server.Model
{
    public class MateriallienContext: DbContext
    {
        public DbSet<Materiallien> Materialliens { get; set; }

        public MateriallienContext(DbContextOptions options) : base(options)
        {

        }
    }
}
