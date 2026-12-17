using Dinari.DTOs;

namespace Dinari.Services;

public interface ITransactionService
{
    Task<IEnumerable<TransactionDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TransactionDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(TransactionDto? Created, string? Error)> AddAsync(TransactionWriteDto dto, CancellationToken cancellationToken = default);
    Task<(bool Found, string? Error)> UpdateAsync(int id, TransactionWriteDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
