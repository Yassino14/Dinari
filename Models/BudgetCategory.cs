using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Dinari.Models;

public class BudgetCategory
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom de la catégorie budgétaire est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom")]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Le plafond mensuel en TND est obligatoire.")]
    [Range(0.001, 1000000.000, ErrorMessage = "Le plafond doit être supérieur à 0.000 TND.")]
    [Column(TypeName = "decimal(18, 3)")]
    [Display(Name = "Plafond mensuel (TND)")]
    public decimal MonthlyLimitTnd { get; set; }

    [Display(Name = "Catégorie associée")]
    public TransactionCategory Category { get; set; } = TransactionCategory.Other;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
