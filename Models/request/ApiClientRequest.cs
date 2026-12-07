using System.ComponentModel.DataAnnotations;

namespace ActivosFijos.Api.Models;

public sealed class ApiClientRequest
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Nombre { get; init; } = string.Empty;

    public DateTime? FechaExpiracion { get; init; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; init; } = "A";
}