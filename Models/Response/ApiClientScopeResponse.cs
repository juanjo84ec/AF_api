namespace AF_api.Models.Response;

public sealed record ApiClientScopeResponse(
    int IdApiClientScope,
    int IdApiClient,
    string ClientId,
    string NombreCliente,
    int IdApiScope,
    string CodigoScope,
    DateTime FechaRegistro,
    string EstadoRegistro
);