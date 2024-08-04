using Microsoft.EntityFrameworkCore;
using NachhaltigekitMaterialdatenbank.Models;

namespace NachhaltigekitMaterialdatenbank.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Flow> Flows { get; set; }
        public DbSet<LciaMethod> LciaMethods { get; set; }
        public DbSet<LciaMethodCf> LciaMethodsCf { get; set; }
        public DbSet<FlowProperty> FlowProperties { get; set; }
        public DbSet<UnitGroup> UnitGroups { get; set; }
        public DbSet<FlowsOther> FlowsOther { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public ApplicationDbContext()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Flow>(entity =>
            {
                entity.HasKey(e => e.FLOW_uuid);
                entity.Property(e => e.FLOW_uuid).IsRequired();
            });

            modelBuilder.Entity<LciaMethod>(entity =>
            {
                entity.HasKey(e => e.LCIAMethod_uuid_EF31);
                entity.Property(e => e.LCIAMethod_uuid_EF31).IsRequired();
            });

            modelBuilder.Entity<LciaMethodCf>(entity =>
            {
                entity.HasKey(e => new { e.FLOW_uuid, e.LCIAMethod_uuid_EF31 });
                entity.HasOne(e => e.Flow)
                      .WithMany(f => f.LciaMethodCfs)
                      .HasForeignKey(e => e.FLOW_uuid)
                      .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(e => e.LciaMethod)
                      .WithMany(m => m.LciaMethodCfs)
                      .HasForeignKey(e => e.LCIAMethod_uuid_EF31)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<FlowProperty>(entity =>
            {
                entity.HasKey(e => e.UUID);
                entity.Property(e => e.UUID).IsRequired();
                entity.HasOne(e => e.UnitGroup)
                      .WithMany(ug => ug.FlowProperties)
                      .HasForeignKey(e => e.defaultUnitGroup_cache);
            });

            modelBuilder.Entity<UnitGroup>(entity =>
            {
                entity.HasKey(e => e.UUID);
                entity.Property(e => e.UUID).IsRequired();
            });
        }
    }
}
