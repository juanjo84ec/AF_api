namespace AF_api.Models.Response;

public sealed record CategoriaResponse(
    int IdCategoria,
    string Nombre,
    string? Descripcion,
    DateTime FechaRegistro,
    string EstadoRegistro
);