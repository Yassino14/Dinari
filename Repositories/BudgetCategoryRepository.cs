using Dinari.Data;
using Dinari.Models;
using Microsoft.EntityFrameworkCore;

namespace Dinari.Repositories;

public class BudgetCategoryRepository : IBudgetCategoryRepository
{
    private readonly AppDbContext _context;

    public BudgetCategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<BudgetCategory>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.BudgetCategories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<BudgetCategory?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.BudgetCategories.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        string normalized = name.Trim().ToLowerInvariant();
        return await _context.BudgetCategories.AnyAsync(
            c => c.Name.ToLower() == normalized && (!excludeId.HasValue || c.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task AddAsync(BudgetCategory category, CancellationToken cancellationToken = default)
    {
        _context.BudgetCategories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(BudgetCategory category, CancellationToken cancellationToken = default)
    {
        _context.BudgetCategories.Update(category);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(BudgetCategory category, CancellationToken cancellationToken = default)
    {
        _context.BudgetCategories.Remove(category);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
