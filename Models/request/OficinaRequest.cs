using System.ComponentModel.DataAnnotations;

namespace ActivosFijos.Api.Models;

public sealed class OficinaRequest
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Nombre { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int IdCampus { get; init; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; init; } = "A";
}