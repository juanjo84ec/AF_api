namespace AF_api.Models.Response;

public sealed record OficinaResponse(
    int IdOficina,
    int IdCampus,
    string Campus,
    string Nombre,
    DateTime FechaRegistro,
    string EstadoRegistro
);