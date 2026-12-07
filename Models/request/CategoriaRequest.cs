using System.ComponentModel.DataAnnotations;

namespace ActivosFijos.Api.Models;

public sealed class CategoriaRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Nombre { get; init; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; init; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; init; } = "A";
}