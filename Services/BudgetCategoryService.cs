using Dinari.DTOs;
using Dinari.Models;
using Dinari.Repositories;

namespace Dinari.Services;

public class BudgetCategoryService : IBudgetCategoryService
{
    private readonly IBudgetCategoryRepository _repository;

    public BudgetCategoryService(IBudgetCategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BudgetCategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        return items.Select(MapToDto).ToList();
    }

    public async Task<BudgetCategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        return item == null ? null : MapToDto(item);
    }

    public async Task<(BudgetCategoryDto? Created, string? Error)> AddAsync(BudgetCategoryWriteDto dto, CancellationToken cancellationToken = default)
    {
        string trimmedName = dto.Name.Trim();
        if (await _repository.ExistsByNameAsync(trimmedName, null, cancellationToken))
        {
            return (null, "Une catégorie budgétaire avec ce nom existe déjà.");
        }

        var entity = new BudgetCategory
        {
            Name = trimmedName,
            Description = dto.Description?.Trim(),
            MonthlyLimitTnd = Math.Round(dto.MonthlyLimitTnd, 3, MidpointRounding.AwayFromZero),
            Category = dto.Category,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _repository.AddAsync(entity, cancellationToken);
        return (MapToDto(entity), null);
    }

    public async Task<(bool Found, string? Error)> UpdateAsync(int id, BudgetCategoryWriteDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            return (false, null);
        }

        string trimmedName = dto.Name.Trim();
        if (await _repository.ExistsByNameAsync(trimmedName, id, cancellationToken))
        {
            return (true, "Une autre catégorie budgétaire utilise déjà ce nom.");
        }

        existing.Name = trimmedName;
        existing.Description = dto.Description?.Trim();
        existing.MonthlyLimitTnd = Math.Round(dto.MonthlyLimitTnd, 3, MidpointRounding.AwayFromZero);
        existing.Category = dto.Category;

        await _repository.UpdateAsync(existing, cancellationToken);
        return (true, null);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            return false;
        }

        await _repository.DeleteAsync(existing, cancellationToken);
        return true;
    }

    private static BudgetCategoryDto MapToDto(BudgetCategory entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Description = entity.Description,
        MonthlyLimitTnd = entity.MonthlyLimitTnd,
        Category = entity.Category,
        CategoryName = entity.Category.ToString(),
        CreatedAtUtc = entity.CreatedAtUtc
    };
}
