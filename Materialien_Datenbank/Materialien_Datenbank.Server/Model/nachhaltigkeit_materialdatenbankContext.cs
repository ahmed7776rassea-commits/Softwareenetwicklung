using Microsoft.EntityFrameworkCore;

namespace Materialien_Datenbank.Server.Model
{
    public class nachhaltigkeit_materialdatenbankContext : DbContext
    {
        public nachhaltigkeit_materialdatenbankContext(DbContextOptions<nachhaltigkeit_materialdatenbankContext> options)
            : base(options)
        {
        }

        public DbSet<FlowProperties> FlowProperties { get; set; }
        public DbSet<Flows> Flows { get; set; }
        public DbSet<FlowsOther> FlowsOthers { get; set; }
        public DbSet<LciaMethod> LciaMethods { get; set; }
        public DbSet<Lciamethod_cf> LciamethodCfs { get; set; }
        public DbSet<UnitGroup> UnitGroups { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure primary keys
            modelBuilder.Entity<FlowProperties>()
                .HasKey(e => e.UUID);

            modelBuilder.Entity<Flows>()
                .HasKey(e => e.FLOW_uuid);

            modelBuilder.Entity<FlowsOther>()
                .HasKey(e => e.Flowuuid);

            modelBuilder.Entity<LciaMethod>()
                .HasKey(e => e.LCIAMethod_uuid_Ef31);

            modelBuilder.Entity<UnitGroup>()
                .HasKey(e => e.UUID);

            // Configure composite primary key for Lciamethod_cf
            modelBuilder.Entity<Lciamethod_cf>()
                .HasKey(e => new { e.Flow_uuid, e.Lciamethod_uuid_EF31 });

            // Configure relationships
            modelBuilder.Entity<Lciamethod_cf>()
                .HasOne(e => e.Flow)
                .WithMany(f => f.LciamethodCfs)
                .HasForeignKey(e => e.Flow_uuid);

            modelBuilder.Entity<Lciamethod_cf>()
                .HasOne(e => e.LciaMethod)
                .WithMany(l => l.LciamethodCfs)
                .HasForeignKey(e => e.Lciamethod_uuid_EF31);
        }
    }
}