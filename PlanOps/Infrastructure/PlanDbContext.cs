using Microsoft.EntityFrameworkCore;
using PlanOps.Domain.PlanAggregate;

namespace PlanOps.Infrastructure
{
    public class PlanDbContext : DbContext
    {
        public PlanDbContext(DbContextOptions<PlanDbContext> options) : base(options)
        {
        }

        public DbSet<Plan> Plans { get; set; } = null!;
        public DbSet<PlanStep> PlanSteps { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Plan>(b =>
            {
                b.HasKey(p => p.Id);
                b.Property(p => p.Name).IsRequired();
                b.Property(p => p.CreatedAt).IsRequired();
                b.Property(p => p.ModifiedAt).IsRequired();
                b.HasMany(p => p.Steps).WithOne().HasForeignKey(s => s.PlanId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PlanStep>(b =>
            {
                b.HasKey(s => s.Id);
                b.Property(s => s.Title).IsRequired();
                b.Property(s => s.ModifiedAt).IsRequired();
            });
        }
    }
}
