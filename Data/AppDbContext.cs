using Dinari.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Dinari.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<CsvImportBatch> CsvImportBatches => Set<CsvImportBatch>();
    public DbSet<BudgetCategory> BudgetCategories => Set<BudgetCategory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ApplicationUser>(entity =>
        {
            entity.Property(u => u.MonthlySavingsGoalTnd).HasPrecision(18, 3);
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.AmountTnd).HasPrecision(18, 3);
            entity.HasIndex(t => t.Date);
            entity.HasIndex(t => t.Category);
            entity.HasIndex(t => t.ImportBatchId);
            entity.HasIndex(t => t.ExternalHash).IsUnique();
        });

        modelBuilder.Entity<CsvImportBatch>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.TotalIncomeTnd).HasPrecision(18, 3);
            entity.Property(b => b.TotalExpensesTnd).HasPrecision(18, 3);
            entity.HasIndex(b => b.ImportedAtUtc);
        });

        modelBuilder.Entity<BudgetCategory>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.MonthlyLimitTnd).HasPrecision(18, 3);
            entity.HasIndex(c => c.Name).IsUnique();
        });
    }
}
