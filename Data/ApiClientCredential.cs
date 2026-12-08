namespace ActivosFijos.Api.Data;

internal sealed class ApiClientCredential
{
    public int IdApiClient { get; set; }
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecretHash { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public DateTime? FechaExpiracion { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string EstadoRegistro { get; set; } = string.Empty;
    public List<string> Scopes { get; set; } = [];
}