namespace AF_api.Models.Response;

public sealed record AsignacionResponse(
    int IdAsignacion,
    int IdEquipo,
    string Nombre,
    int IdUsuario,
    string Usuario,
    int IdOficina,
    string Oficina,
    DateTime FechaEntrega,
    DateTime? FechaDevolucion,
    DateTime FechaRegistro,
    string EstadoRegistro
);