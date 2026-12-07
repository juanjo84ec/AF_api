using System.ComponentModel.DataAnnotations;

namespace ActivosFijos.Api.Models;

public sealed class UsuarioRequest
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Usuario { get; init; } = string.Empty;

    [StringLength(128, MinimumLength = 8)]
    public string? Password { get; init; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; init; } = "A";
}