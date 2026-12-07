using System.ComponentModel.DataAnnotations;

namespace ActivosFijos.Api.Models;

public sealed class FabricanteRequest
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Nombre { get; init; } = string.Empty;

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; init; } = "A";
}