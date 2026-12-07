namespace AF_api.Models.Response;

public sealed record ApiScopeResponse(
    int IdApiScope,
    string Codigo,
    string Descripcion,
    DateTime FechaRegistro,
    string EstadoRegistro
);