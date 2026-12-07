using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;

namespace ActivosFijos.Api.Data;

public sealed class FabricanteRepository(SqlConnectionFactory connectionFactory)
{
    public async Task<IReadOnlyList<FabricanteResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT id_fabricante AS IdFabricante,
                   nombre AS Nombre,
                   fecha_registro AS FechaRegistro,
                   estado_registro AS EstadoRegistro
            FROM dbo.fabricante
            ORDER BY nombre;
            """;

        var fabricantes = await connection.QueryAsync<FabricanteResponse>(sql);

        return fabricantes.AsList();
    }

    private const string SelectPorIdSql = """
    SELECT id_fabricante AS IdFabricante,
           nombre AS Nombre,
           fecha_registro AS FechaRegistro,
           estado_registro AS EstadoRegistro
    FROM dbo.fabricante
    WHERE id_fabricante = @Id;
    """;

    public async Task<FabricanteResponse> CrearAsync(FabricanteRequest fabricante)
    {
        await using var connection = connectionFactory.Create();

        const string insertSql = """
        INSERT INTO dbo.fabricante (nombre, estado_registro)
        OUTPUT INSERTED.id_fabricante
        VALUES (@Nombre, @EstadoRegistro);
        """;

        var id = await connection.ExecuteScalarAsync<int>(insertSql, new
        {
            Nombre = fabricante.Nombre.Trim(),
            fabricante.EstadoRegistro
        });

        return await connection.QuerySingleAsync<FabricanteResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<FabricanteResponse?> ActualizarAsync(
        int id,
        FabricanteRequest fabricante)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.fabricante
        SET nombre = @Nombre,
            estado_registro = @EstadoRegistro
        WHERE id_fabricante = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            Nombre = fabricante.Nombre.Trim(),
            fabricante.EstadoRegistro
        });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<FabricanteResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<FabricanteResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.fabricante
        SET estado_registro = 'I'
        WHERE id_fabricante = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new { Id = id });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<FabricanteResponse>(
            SelectPorIdSql, new { Id = id });
    }
}