using System.ComponentModel.DataAnnotations;

namespace AF_api.Models.Response;

public sealed class CampusResponse
{
    public int IdCampus { get; set; }

    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Nombre { get; set; } = string.Empty;

    public DateTime FechaRegistro { get; set; }

    public string? EstadoRegistro { get; set; }
}