using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Dinari.Models;

public class ApplicationUser : IdentityUser
{
    [Required(ErrorMessage = "Le nom complet est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Nom complet")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "La ville est obligatoire.")]
    [StringLength(100)]
    [Display(Name = "Ville")]
    public string City { get; set; } = string.Empty;

    [Range(0, 1000000, ErrorMessage = "L'objectif d'épargne doit être positif.")]
    [Column(TypeName = "decimal(18, 3)")]
    [Display(Name = "Objectif d'épargne mensuel (TND)")]
    public decimal MonthlySavingsGoalTnd { get; set; } = 400.000m;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
