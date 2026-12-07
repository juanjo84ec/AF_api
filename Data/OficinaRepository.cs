using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;

namespace ActivosFijos.Api.Data;

public sealed class OficinaRepository(SqlConnectionFactory connectionFactory)
{
    public async Task<IReadOnlyList<OficinaResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT o.id_oficina AS IdOficina,
                   o.id_campus AS IdCampus,
                   c.nombre AS Campus,
                   o.nombre AS Nombre,
                   o.fecha_registro AS FechaRegistro,
                   o.estado_registro AS EstadoRegistro
            FROM dbo.oficina AS o
            INNER JOIN dbo.campus AS c ON c.id_campus = o.id_campus
            ORDER BY c.nombre, o.nombre;
            """;

        var oficinas = await connection.QueryAsync<OficinaResponse>(sql);

        return oficinas.AsList();
    }
    private const string SelectPorIdSql = """
    SELECT o.id_oficina AS IdOficina,
           o.id_campus AS IdCampus,
           c.nombre AS Campus,
           o.nombre AS Nombre,
           o.fecha_registro AS FechaRegistro,
           o.estado_registro AS EstadoRegistro
    FROM dbo.oficina AS o
    INNER JOIN dbo.campus AS c ON c.id_campus = o.id_campus
    WHERE o.id_oficina = @Id;
    """;

    public async Task<OficinaResponse> CrearAsync(OficinaRequest oficina)
    {
        await using var connection = connectionFactory.Create();

        const string insertSql = """
        INSERT INTO dbo.oficina (id_campus, nombre, estado_registro)
        OUTPUT INSERTED.id_oficina
        VALUES (@IdCampus, @Nombre, @EstadoRegistro);
        """;

        var id = await connection.ExecuteScalarAsync<int>(
            insertSql,
            new
            {
                oficina.IdCampus,
                Nombre = oficina.Nombre.Trim(),
                oficina.EstadoRegistro
            });

        return await connection.QuerySingleAsync<OficinaResponse>(
            SelectPorIdSql,
            new { Id = id });
    }

    public async Task<OficinaResponse?> ActualizarAsync(
        int id,
        OficinaRequest oficina)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.oficina
        SET id_campus = @IdCampus,
            nombre = @Nombre,
            estado_registro = @EstadoRegistro
        WHERE id_oficina = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            oficina.IdCampus,
            Nombre = oficina.Nombre.Trim(),
            oficina.EstadoRegistro
        });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<OficinaResponse>(
            SelectPorIdSql,
            new { Id = id });
    }

    public async Task<OficinaResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.oficina
        SET estado_registro = 'I'
        WHERE id_oficina = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new { Id = id });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<OficinaResponse>(
            SelectPorIdSql,
            new { Id = id });
    }
}