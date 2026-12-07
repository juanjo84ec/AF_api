using System.ComponentModel.DataAnnotations;

namespace ActivosFijos.Api.Models;

public sealed class ApiScopeRequest
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Codigo { get; init; } = string.Empty;

    [Required]
    [StringLength(250, MinimumLength = 1)]
    public string Descripcion { get; init; } = string.Empty;

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; init; } = "A";
}