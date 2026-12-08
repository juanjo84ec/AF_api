using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;

namespace ActivosFijos.Api.Data;

public sealed class ApiClientRepository(
    SqlConnectionFactory connectionFactory)
{
    private const string SelectPorIdSql = """
        SELECT id_api_client AS IdApiClient,
               client_id AS ClientId,
               nombre AS Nombre,
               fecha_expiracion AS FechaExpiracion,
               fecha_registro AS FechaRegistro,
               estado_registro AS EstadoRegistro
        FROM dbo.api_client
        WHERE id_api_client = @Id;
        """;

    public async Task<IReadOnlyList<ApiClientResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT id_api_client AS IdApiClient,
                   client_id AS ClientId,
                   nombre AS Nombre,
                   fecha_expiracion AS FechaExpiracion,
                   fecha_registro AS FechaRegistro,
                   estado_registro AS EstadoRegistro
            FROM dbo.api_client
            ORDER BY nombre;
            """;

        var clientes = await connection.QueryAsync<ApiClientResponse>(sql);

        return clientes.AsList();
    }

    public async Task<ApiClientResponse> CrearAsync(
        string clientId,
        string secretHash,
        ApiClientRequest request)
    {
        await using var connection = connectionFactory.Create();

        const string insertSql = """
            INSERT INTO dbo.api_client
                (client_id, client_secret_hash, nombre,
                 fecha_expiracion, estado_registro)
            OUTPUT INSERTED.id_api_client
            VALUES
                (@ClientId, @SecretHash, @Nombre,
                 @FechaExpiracion, @EstadoRegistro);
            """;

        var id = await connection.ExecuteScalarAsync<int>(insertSql, new
        {
            ClientId = clientId,
            SecretHash = secretHash,
            Nombre = request.Nombre.Trim(),
            request.FechaExpiracion,
            request.EstadoRegistro
        });

        return await connection.QuerySingleAsync<ApiClientResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<ApiClientResponse?> ActualizarAsync(
        int id,
        ApiClientRequest request)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            UPDATE dbo.api_client
            SET nombre = @Nombre,
                fecha_expiracion = @FechaExpiracion,
                estado_registro = @EstadoRegistro
            WHERE id_api_client = @Id;
            """;

        var filas = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            Nombre = request.Nombre.Trim(),
            request.FechaExpiracion,
            request.EstadoRegistro
        });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<ApiClientResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<ApiClientResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            UPDATE dbo.api_client
            SET estado_registro = 'I'
            WHERE id_api_client = @Id;
            """;

        var filas = await connection.ExecuteAsync(sql, new { Id = id });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<ApiClientResponse>(
            SelectPorIdSql, new { Id = id });
    }
    internal async Task<ApiClientCredential?> ObtenerParaAutenticacionAsync(
      string clientId)
    {
        await using var connection = connectionFactory.Create();

        const string clienteSql = """
        SELECT id_api_client AS IdApiClient,
               client_id AS ClientId,
               client_secret_hash AS ClientSecretHash,
               nombre AS Nombre,
               fecha_expiracion AS FechaExpiracion,
               fecha_registro AS FechaRegistro,
               estado_registro AS EstadoRegistro
        FROM dbo.api_client
        WHERE client_id = @ClientId
          AND estado_registro = 'A';
        """;

        var cliente = await connection.QuerySingleOrDefaultAsync<ApiClientCredential>(
            clienteSql, new { ClientId = clientId });

        if (cliente is null)
            return null;

        const string scopesSql = """
        SELECT s.codigo
        FROM dbo.api_client_scope AS acs
        INNER JOIN dbo.api_scope AS s
            ON s.id_api_scope = acs.id_api_scope
        WHERE acs.id_api_client = @IdApiClient
          AND acs.estado_registro = 'A'
          AND s.estado_registro = 'A'
        ORDER BY s.codigo;
        """;

        var scopes = await connection.QueryAsync<string>(
            scopesSql, new { cliente.IdApiClient });

        cliente.Scopes = scopes.AsList();

        return cliente;
    }
}