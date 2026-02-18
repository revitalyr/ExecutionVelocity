using ExecutionVelocity.Core.Entities;
using ExecutionVelocity.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace ExecutionVelocity.Core.Data;

public class ExecutionVelocityDbContext : DbContext
{
    public ExecutionVelocityDbContext(DbContextOptions<ExecutionVelocityDbContext> options)
        : base(options)
    {
    }

    public DbSet<ASIN> ASINs { get; set; }
    public DbSet<Cluster> Clusters { get; set; }
    public DbSet<Portfolio> Portfolios { get; set; }
    public DbSet<WorkflowStatus> WorkflowStatuses { get; set; }
    public DbSet<ASINSnapshot> ASINSnapshots { get; set; }
    public DbSet<ClusterSnapshot> ClusterSnapshots { get; set; }
    public DbSet<PortfolioSnapshot> PortfolioSnapshots { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

// ASIN Configuration
        modelBuilder.Entity<ASIN>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Value).IsRequired();
            entity.Property(a => a.Title).IsRequired();
            entity.HasOne(a => a.Cluster)
                .WithMany(c => c.ASINs)
                .HasForeignKey(a => a.ClusterId);
            entity.HasOne(a => a.Portfolio)
                .WithMany()
                .HasForeignKey(a => a.PortfolioId);
        });

        // Cluster Configuration
        modelBuilder.Entity<Cluster>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired();
            entity.HasMany(c => c.ASINs)
                .WithOne(a => a.Cluster)
                .HasForeignKey(a => a.ClusterId);
        });

        // Portfolio Configuration
        modelBuilder.Entity<Portfolio>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired();
            entity.HasMany(p => p.Clusters)
                .WithOne(c => c.Portfolio)
                .HasForeignKey(c => c.PortfolioId);
        });

        // WorkflowStatus Configuration
        modelBuilder.Entity<WorkflowStatus>(entity =>
        {
            entity.HasKey(ws => ws.Id);
            entity.Property(ws => ws.ASINId).IsRequired(false);
            entity.HasOne(ws => ws.ASIN)
                .WithMany(a => a.WorkflowStatuses)
                .HasForeignKey(ws => ws.ASINId);
        });

        // Snapshot Configuration
        modelBuilder.Entity<ASINSnapshot>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.ASINId).IsRequired();
            entity.HasOne(s => s.ASIN)
                .WithMany()
                .HasForeignKey(s => s.ASINId);
        });

        modelBuilder.Entity<ClusterSnapshot>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.ClusterId).IsRequired();
            entity.HasOne(s => s.Cluster)
                .WithMany()
                .HasForeignKey(s => s.ClusterId);
        });

        modelBuilder.Entity<PortfolioSnapshot>(entity =>
        {
            entity.HasKey(s => s.Id);
            entity.Property(s => s.PortfolioId).IsRequired();
            entity.HasOne(s => s.Portfolio)
                .WithMany()
                .HasForeignKey(s => s.PortfolioId);
        });
    }
}
