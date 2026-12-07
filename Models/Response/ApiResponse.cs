namespace AF_api.Models.Response;

public sealed record ApiResponse<T>(
    bool Exito,
    string Mensaje,
    T? Datos,
    IReadOnlyDictionary<string, string[]>? Errores = null
);