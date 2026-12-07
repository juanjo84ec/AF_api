namespace AF_api.Models.Response;

public sealed record UsuarioResponse(
    int IdUsuario,
    string Usuario,
    DateTime FechaRegistro,
    string EstadoRegistro
);