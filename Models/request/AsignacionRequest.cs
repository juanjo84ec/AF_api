using System.ComponentModel.DataAnnotations;

namespace ActivosFijos.Api.Models;

public sealed class AsignacionRequest
{
    [Range(1, int.MaxValue)]
    public int IdEquipo { get; init; }

    [Range(1, int.MaxValue)]
    public int IdUsuario { get; init; }

    [Range(1, int.MaxValue)]
    public int IdOficina { get; init; }

    public DateTime FechaEntrega { get; init; }

    public DateTime? FechaDevolucion { get; init; }
}