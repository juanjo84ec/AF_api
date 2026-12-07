namespace AF_api.Models.Response;

public sealed record EquipoResponse(
    int IdEquipo,
    int IdCategoria,
    string Categoria,
    int IdFabricante,
    string Fabricante,
    string Nombre,
    string CodigoBarras,
    string? NumeroSerie,
    string? EstadoSalida,
    DateTime FechaRegistro,
    string EstadoRegistro
);