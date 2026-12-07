using System.ComponentModel.DataAnnotations;

namespace ActivosFijos.Api.Models;

public sealed class MantenimientoRequest
{
    [Range(1, int.MaxValue)]
    public int IdEquipo { get; init; }

    public DateTime FechaMantenimiento { get; init; }

    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string Descripcion { get; init; } = string.Empty;

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal? Costo { get; init; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; init; } = "A";
}