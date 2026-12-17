using Dinari.DTOs;

namespace Dinari.Services;

public interface IBudgetCategoryService
{
    Task<IEnumerable<BudgetCategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<BudgetCategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(BudgetCategoryDto? Created, string? Error)> AddAsync(BudgetCategoryWriteDto dto, CancellationToken cancellationToken = default);
    Task<(bool Found, string? Error)> UpdateAsync(int id, BudgetCategoryWriteDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
