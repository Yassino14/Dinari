using System.ComponentModel.DataAnnotations;
using Dinari.Models;

namespace Dinari.DTOs;

public class BudgetCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal MonthlyLimitTnd { get; set; }
    public TransactionCategory Category { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}

public class BudgetCategoryWriteDto
{
    [Required(ErrorMessage = "Le nom de la catégorie budgétaire est obligatoire.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Le plafond mensuel en TND est obligatoire.")]
    [Range(0.001, 1000000.000, ErrorMessage = "Le plafond doit être supérieur à 0.000 TND.")]
    public decimal MonthlyLimitTnd { get; set; }

    public TransactionCategory Category { get; set; } = TransactionCategory.Other;
}
