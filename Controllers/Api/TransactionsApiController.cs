using Dinari.DTOs;
using Dinari.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dinari.Controllers.Api;

[Route("api/transactions")]
[ApiController]
public class TransactionsApiController : ControllerBase
{
    private readonly ITransactionService _service;

    public TransactionsApiController(ITransactionService service)
    {
        _service = service;
    }

    // GET: api/transactions
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransactionDto>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _service.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    // GET: api/transactions/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TransactionDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await _service.GetByIdAsync(id, cancellationToken);
        if (item == null)
        {
            return NotFound(new { message = "Transaction introuvable." });
        }

        return Ok(item);
    }

    // POST: api/transactions
    [HttpPost]
    public async Task<ActionResult<TransactionDto>> Add([FromBody] TransactionWriteDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (created, error) = await _service.AddAsync(dto, cancellationToken);
        if (error != null)
        {
            return Conflict(new { message = error });
        }

        return CreatedAtAction(nameof(GetById), new { id = created!.Id }, created);
    }

    // PUT: api/transactions/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TransactionWriteDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (found, error) = await _service.UpdateAsync(id, dto, cancellationToken);
        if (!found)
        {
            return NotFound(new { message = "Transaction introuvable." });
        }

        if (error != null)
        {
            return Conflict(new { message = error });
        }

        return Ok(new { message = "Transaction modifiée avec succès." });
    }

    // DELETE: api/transactions/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        bool deleted = await _service.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound(new { message = "Transaction introuvable." });
        }

        return Ok(new { message = "Transaction supprimée avec succès." });
    }
}
