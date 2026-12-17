using Dinari.DTOs;
using Dinari.Models;
using Dinari.Repositories;

namespace Dinari.Services;

public class TransactionService : ITransactionService
{
    private readonly ITransactionRepository _repository;
    private readonly ICategorizationService _categorizationService;
    private readonly ICsvImportService _csvImportService;

    public TransactionService(
        ITransactionRepository repository,
        ICategorizationService categorizationService,
        ICsvImportService csvImportService)
    {
        _repository = repository;
        _categorizationService = categorizationService;
        _csvImportService = csvImportService;
    }

    public async Task<IEnumerable<TransactionDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _repository.GetAllAsync(cancellationToken);
        return items.Select(MapToDto).ToList();
    }

    public async Task<TransactionDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _repository.GetByIdAsync(id, cancellationToken);
        return item == null ? null : MapToDto(item);
    }

    public async Task<(TransactionDto? Created, string? Error)> AddAsync(TransactionWriteDto dto, CancellationToken cancellationToken = default)
    {
        decimal roundedAmount = Math.Round(dto.AmountTnd, 3, MidpointRounding.AwayFromZero);
        string description = dto.Description.Trim();
        string hash = _csvImportService.ComputeTransactionHash(dto.Date, description, roundedAmount, dto.Type);

        if (await _repository.ExistsByHashAsync(hash, null, cancellationToken))
        {
            return (null, "Cette transaction exacte existe déjà (empreinte SHA-256 identique).");
        }

        bool autoCat = dto.AutoCategorize || !dto.Category.HasValue;
        TransactionCategory resolvedCategory = autoCat
            ? _categorizationService.PredictCategory(description, dto.Type)
            : dto.Category!.Value;

        var entity = new Transaction
        {
            Date = dto.Date.Date,
            Description = description,
            AmountTnd = roundedAmount,
            Type = dto.Type,
            Category = resolvedCategory,
            IsAutoCategorized = autoCat,
            ExternalHash = hash,
            SourceLabel = string.IsNullOrWhiteSpace(dto.SourceLabel) ? "API REST" : dto.SourceLabel.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _repository.AddAsync(entity, cancellationToken);
        return (MapToDto(entity), null);
    }

    public async Task<(bool Found, string? Error)> UpdateAsync(int id, TransactionWriteDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing == null)
        {
            return (false, null);
        }

        decimal roundedAmount = Math.Round(dto.AmountTnd, 3, MidpointRounding.AwayFromZero);
        string description = dto.Description.Trim();
        string hash = _csvImportService.ComputeTransactionHash(dto.Date, description, roundedAmount, dto.Type);

        if (await _repository.ExistsByHashAsync(hash, id, cancellationToken))
        {
            return (true, "Une autre transaction identique existe déjà pour cette date.");
        }

        bool autoCat = dto.AutoCategorize || !dto.Category.HasValue;
        TransactionCategory resolvedCategory = autoCat
            ? _categorizationService.PredictCategory(description, dto.Type)
            : dto.Category!.Value;

        existing.Date = dto.Date.Date;
        existing.Description = description;
        existing.AmountTnd = roundedAmount;
        existing.Type = dto.Type;
        existing.Category = resolvedCategory;
        existing.IsAutoCategorized = autoCat;
        existing.ExternalHash = hash;
        if (!string.IsNullOrWhiteSpace(dto.SourceLabel))
        {
            existing.SourceLabel = dto.SourceLabel.Trim();
        }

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

    private static TransactionDto MapToDto(Transaction entity) => new()
    {
        Id = entity.Id,
        Date = entity.Date,
        Description = entity.Description,
        AmountTnd = entity.AmountTnd,
        Type = entity.Type,
        Category = entity.Category,
        IsAutoCategorized = entity.IsAutoCategorized,
        SourceLabel = entity.SourceLabel,
        ImportBatchId = entity.ImportBatchId,
        CreatedAtUtc = entity.CreatedAtUtc
    };
}
