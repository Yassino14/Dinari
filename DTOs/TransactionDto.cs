using System.ComponentModel.DataAnnotations;
using Dinari.Models;

namespace Dinari.DTOs;

public class TransactionDto
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal AmountTnd { get; set; }
    public TransactionType Type { get; set; }
    public TransactionCategory Category { get; set; }
    public bool IsAutoCategorized { get; set; }
    public string SourceLabel { get; set; } = string.Empty;
    public int? ImportBatchId { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class TransactionWriteDto
{
    [Required(ErrorMessage = "La date est obligatoire.")]
    public DateTime Date { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Le libellé est obligatoire.")]
    [StringLength(250)]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Le montant en TND est obligatoire.")]
    [Range(0.001, 1000000.000, ErrorMessage = "Le montant doit être supérieur à 0.000 TND.")]
    public decimal AmountTnd { get; set; }

    public TransactionType Type { get; set; } = TransactionType.Expense;

    public TransactionCategory? Category { get; set; }

    public bool AutoCategorize { get; set; } = true;

    [StringLength(150)]
    public string? SourceLabel { get; set; }
}
