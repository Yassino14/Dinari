using Dinari.DTOs;
using Dinari.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dinari.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class BudgetCategoriesController : ControllerBase
{
    private readonly IBudgetCategoryService _service;

    public BudgetCategoriesController(IBudgetCategoryService service)
    {
        _service = service;
    }

    // GET: api/budgetcategories
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BudgetCategoryDto>>> GetAll(CancellationToken cancellationToken)
    {
        var items = await _service.GetAllAsync(cancellationToken);
        return Ok(items);
    }

    // GET: api/budgetcategories/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BudgetCategoryDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var item = await _service.GetByIdAsync(id, cancellationToken);
        if (item == null)
        {
            return NotFound(new { message = "Catégorie budgétaire introuvable." });
        }

        return Ok(item);
    }

    // POST: api/budgetcategories
    [HttpPost]
    public async Task<ActionResult<BudgetCategoryDto>> Add([FromBody] BudgetCategoryWriteDto dto, CancellationToken cancellationToken)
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

    // PUT: api/budgetcategories/5
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] BudgetCategoryWriteDto dto, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (found, error) = await _service.UpdateAsync(id, dto, cancellationToken);
        if (!found)
        {
            return NotFound(new { message = "Catégorie budgétaire introuvable." });
        }

        if (error != null)
        {
            return Conflict(new { message = error });
        }

        return Ok(new { message = "Catégorie budgétaire modifiée avec succès." });
    }

    // DELETE: api/budgetcategories/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        bool deleted = await _service.DeleteAsync(id, cancellationToken);
        if (!deleted)
        {
            return NotFound(new { message = "Catégorie budgétaire introuvable." });
        }

        return Ok(new { message = "Catégorie budgétaire supprimée avec succès." });
    }
}
