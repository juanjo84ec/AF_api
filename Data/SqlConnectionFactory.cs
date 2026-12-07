using Microsoft.Data.SqlClient;

namespace ActivosFijos.Api.Data;

public sealed class SqlConnectionFactory(IConfiguration configuration)
{
    private readonly string _connectionString =
        configuration.GetConnectionString("ActivosFijos")
        ?? throw new InvalidOperationException(
            "No se configuró la conexión 'ActivosFijos'.");

    public SqlConnection Create() => new(_connectionString);
}