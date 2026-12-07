using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;

namespace ActivosFijos.Api.Data;

public sealed class ApiScopeRepository(
    SqlConnectionFactory connectionFactory)
{
    private const string SelectPorIdSql = """
        SELECT id_api_scope AS IdApiScope,
               codigo AS Codigo,
               descripcion AS Descripcion,
               fecha_registro AS FechaRegistro,
               estado_registro AS EstadoRegistro
        FROM dbo.api_scope
        WHERE id_api_scope = @Id;
        """;

    public async Task<IReadOnlyList<ApiScopeResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT id_api_scope AS IdApiScope,
                   codigo AS Codigo,
                   descripcion AS Descripcion,
                   fecha_registro AS FechaRegistro,
                   estado_registro AS EstadoRegistro
            FROM dbo.api_scope
            ORDER BY codigo;
            """;

        var scopes = await connection.QueryAsync<ApiScopeResponse>(sql);

        return scopes.AsList();
    }

    public async Task<ApiScopeResponse> CrearAsync(ApiScopeRequest request)
    {
        await using var connection = connectionFactory.Create();

        const string insertSql = """
            INSERT INTO dbo.api_scope
                (codigo, descripcion, estado_registro)
            OUTPUT INSERTED.id_api_scope
            VALUES
                (@Codigo, @Descripcion, @EstadoRegistro);
            """;

        var id = await connection.ExecuteScalarAsync<int>(insertSql, new
        {
            Codigo = request.Codigo.Trim(),
            Descripcion = request.Descripcion.Trim(),
            request.EstadoRegistro
        });

        return await connection.QuerySingleAsync<ApiScopeResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<ApiScopeResponse?> ActualizarAsync(
        int id,
        ApiScopeRequest request)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            UPDATE dbo.api_scope
            SET codigo = @Codigo,
                descripcion = @Descripcion,
                estado_registro = @EstadoRegistro
            WHERE id_api_scope = @Id;
            """;

        var filas = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            Codigo = request.Codigo.Trim(),
            Descripcion = request.Descripcion.Trim(),
            request.EstadoRegistro
        });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<ApiScopeResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<ApiScopeResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            UPDATE dbo.api_scope
            SET estado_registro = 'I'
            WHERE id_api_scope = @Id;
            """;

        var filas = await connection.ExecuteAsync(sql, new { Id = id });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<ApiScopeResponse>(
            SelectPorIdSql, new { Id = id });
    }
}