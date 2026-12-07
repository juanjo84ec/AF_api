namespace AF_api.Models.Response;

public sealed record ApiClientResponse(
    int IdApiClient,
    string ClientId,
    string Nombre,
    DateTime? FechaExpiracion,
    DateTime FechaRegistro,
    string EstadoRegistro
);