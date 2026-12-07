using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;

namespace ActivosFijos.Api.Data;

public sealed class ApiClientScopeRepository(
    SqlConnectionFactory connectionFactory)
{
    private const string SelectPorIdSql = """
        SELECT acs.id_api_client_scope AS IdApiClientScope,
               acs.id_api_client AS IdApiClient,
               ac.client_id AS ClientId,
               ac.nombre AS NombreCliente,
               acs.id_api_scope AS IdApiScope,
               s.codigo AS CodigoScope,
               acs.fecha_registro AS FechaRegistro,
               acs.estado_registro AS EstadoRegistro
        FROM dbo.api_client_scope AS acs
        INNER JOIN dbo.api_client AS ac
            ON ac.id_api_client = acs.id_api_client
        INNER JOIN dbo.api_scope AS s
            ON s.id_api_scope = acs.id_api_scope
        WHERE acs.id_api_client_scope = @Id;
        """;

    public async Task<IReadOnlyList<ApiClientScopeResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT acs.id_api_client_scope AS IdApiClientScope,
                   acs.id_api_client AS IdApiClient,
                   ac.client_id AS ClientId,
                   ac.nombre AS NombreCliente,
                   acs.id_api_scope AS IdApiScope,
                   s.codigo AS CodigoScope,
                   acs.fecha_registro AS FechaRegistro,
                   acs.estado_registro AS EstadoRegistro
            FROM dbo.api_client_scope AS acs
            INNER JOIN dbo.api_client AS ac
                ON ac.id_api_client = acs.id_api_client
            INNER JOIN dbo.api_scope AS s
                ON s.id_api_scope = acs.id_api_scope
            ORDER BY ac.nombre, s.codigo;
            """;

        var relaciones =
            await connection.QueryAsync<ApiClientScopeResponse>(sql);

        return relaciones.AsList();
    }

    public async Task<ApiClientScopeResponse> CrearAsync(
        ApiClientScopeRequest request)
    {
        await using var connection = connectionFactory.Create();

        const string insertSql = """
            INSERT INTO dbo.api_client_scope
                (id_api_client, id_api_scope, estado_registro)
            OUTPUT INSERTED.id_api_client_scope
            VALUES
                (@IdApiClient, @IdApiScope, @EstadoRegistro);
            """;

        var id = await connection.ExecuteScalarAsync<int>(
            insertSql, request);

        return await connection.QuerySingleAsync<ApiClientScopeResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<ApiClientScopeResponse?> ActualizarAsync(
        int id,
        ApiClientScopeRequest request)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            UPDATE dbo.api_client_scope
            SET id_api_client = @IdApiClient,
                id_api_scope = @IdApiScope,
                estado_registro = @EstadoRegistro
            WHERE id_api_client_scope = @Id;
            """;

        var filas = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            request.IdApiClient,
            request.IdApiScope,
            request.EstadoRegistro
        });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<ApiClientScopeResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<ApiClientScopeResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            UPDATE dbo.api_client_scope
            SET estado_registro = 'I'
            WHERE id_api_client_scope = @Id;
            """;

        var filas = await connection.ExecuteAsync(sql, new { Id = id });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<ApiClientScopeResponse>(
            SelectPorIdSql, new { Id = id });
    }
}