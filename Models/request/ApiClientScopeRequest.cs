using System.ComponentModel.DataAnnotations;

namespace ActivosFijos.Api.Models;

public sealed class ApiClientScopeRequest
{
    [Range(1, int.MaxValue)]
    public int IdApiClient { get; init; }

    [Range(1, int.MaxValue)]
    public int IdApiScope { get; init; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; init; } = "A";
}