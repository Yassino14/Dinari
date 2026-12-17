using Dinari.Models;

namespace Dinari.Repositories;

public interface IBudgetCategoryRepository
{
    Task<IEnumerable<BudgetCategory>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<BudgetCategory?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default);
    Task AddAsync(BudgetCategory category, CancellationToken cancellationToken = default);
    Task UpdateAsync(BudgetCategory category, CancellationToken cancellationToken = default);
    Task DeleteAsync(BudgetCategory category, CancellationToken cancellationToken = default);
}
