using Microsoft.EntityFrameworkCore;
using NachhaltigkeitMaterialdatenbank.Models;

namespace NachhaltigkeitMaterialdatenbank.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Flow> Flows { get; set; }
        public DbSet<FlowProperty> FlowProperties { get; set; }
        public DbSet<FlowOther> FlowsOther { get; set; }
        public DbSet<LciaMethod> LciaMethods { get; set; }
        public DbSet<LciaMethodCf> LciaMethodsCf { get; set; }
        public DbSet<UnitGroup> UnitGroups { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Flow>().ToTable("flows");
            modelBuilder.Entity<FlowProperty>().ToTable("flowproperties");
            modelBuilder.Entity<FlowOther>().ToTable("flowsother");
            modelBuilder.Entity<LciaMethod>().ToTable("lciamethods");
            modelBuilder.Entity<LciaMethodCf>().ToTable("lciamethods_cf");
            modelBuilder.Entity<UnitGroup>().ToTable("unitgroups");

            modelBuilder.Entity<FlowProperty>()
                .HasOne(fp => fp.DefaultUnitGroup)
                .WithMany(ug => ug.FlowProperties)
                .HasForeignKey(fp => fp.DefaultUnitGroupCache);

            modelBuilder.Entity<LciaMethodCf>()
                .HasOne(lmcf => lmcf.Flow)
                .WithMany()
                .HasForeignKey(lmcf => lmcf.FlowUuid);

            modelBuilder.Entity<LciaMethodCf>()
                .HasOne(lmcf => lmcf.LciaMethod)
                .WithMany()
                .HasForeignKey(lmcf => lmcf.LciaMethodUuidEf31);
        }
    }
}
