namespace AF_api.Models.Response;

public sealed record FabricanteResponse(
    int IdFabricante,
    string Nombre,
    DateTime FechaRegistro,
    string EstadoRegistro
);