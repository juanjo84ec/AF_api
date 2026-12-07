using System.ComponentModel.DataAnnotations;

namespace ActivosFijos.Api.Models;

public sealed class EquipoRequest
{
    [Range(1, int.MaxValue)]
    public int IdCategoria { get; init; }

    [Range(1, int.MaxValue)]
    public int IdFabricante { get; init; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Nombre { get; init; } = string.Empty;

    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string CodigoBarras { get; init; } = string.Empty;

    [StringLength(150)]
    public string? NumeroSerie { get; init; }

    [RegularExpression("^[ODV]$")]
    public string? EstadoSalida { get; init; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; init; } = "A";
}