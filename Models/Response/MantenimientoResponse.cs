namespace AF_api.Models.Response;

public sealed record MantenimientoResponse(
    int IdMantenimiento,
    int IdEquipo,
    string Nombre,
    DateTime FechaMantenimiento,
    string Descripcion,
    decimal? Costo,
    DateTime FechaRegistro,
    string EstadoRegistro
);