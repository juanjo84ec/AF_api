using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;

namespace ActivosFijos.Api.Data;

public sealed class MantenimientoRepository(SqlConnectionFactory connectionFactory)
{
    public async Task<IReadOnlyList<MantenimientoResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT m.id_mantenimiento AS IdMantenimiento,
                   m.id_equipo AS IdEquipo,
                   e.nombre AS Nombre,
                   m.fecha_mantenimiento AS FechaMantenimiento,
                   m.descripcion AS Descripcion,
                   m.costo AS Costo,
                   m.fecha_registro AS FechaRegistro,
                   m.estado_registro AS EstadoRegistro
            FROM dbo.mantenimiento AS m
            INNER JOIN dbo.equipo AS e
                ON e.id_equipo = m.id_equipo
            ORDER BY m.fecha_mantenimiento DESC, m.id_mantenimiento DESC;
            """;

        var mantenimientos =
            await connection.QueryAsync<MantenimientoResponse>(sql);

        return mantenimientos.AsList();
    }
    private const string SelectPorIdSql = """
    SELECT m.id_mantenimiento AS IdMantenimiento,
           m.id_equipo AS IdEquipo,
           e.nombre AS Nombre,
           m.fecha_mantenimiento AS FechaMantenimiento,
           m.descripcion AS Descripcion,
           m.costo AS Costo,
           m.fecha_registro AS FechaRegistro,
           m.estado_registro AS EstadoRegistro
    FROM dbo.mantenimiento AS m
    INNER JOIN dbo.equipo AS e ON e.id_equipo = m.id_equipo
    WHERE m.id_mantenimiento = @Id;
    """;

    public async Task<MantenimientoResponse> CrearAsync(
        MantenimientoRequest mantenimiento)
    {
        await using var connection = connectionFactory.Create();

        const string insertSql = """
        INSERT INTO dbo.mantenimiento
            (id_equipo, fecha_mantenimiento, descripcion, costo, estado_registro)
        OUTPUT INSERTED.id_mantenimiento
        VALUES
            (@IdEquipo, @FechaMantenimiento, @Descripcion, @Costo, @EstadoRegistro);
        """;

        var id = await connection.ExecuteScalarAsync<int>(insertSql, new
        {
            mantenimiento.IdEquipo,
            mantenimiento.FechaMantenimiento,
            Descripcion = mantenimiento.Descripcion.Trim(),
            mantenimiento.Costo,
            mantenimiento.EstadoRegistro
        });

        return await connection.QuerySingleAsync<MantenimientoResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<MantenimientoResponse?> ActualizarAsync(
        int id,
        MantenimientoRequest mantenimiento)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.mantenimiento
        SET id_equipo = @IdEquipo,
            fecha_mantenimiento = @FechaMantenimiento,
            descripcion = @Descripcion,
            costo = @Costo,
            estado_registro = @EstadoRegistro
        WHERE id_mantenimiento = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            mantenimiento.IdEquipo,
            mantenimiento.FechaMantenimiento,
            Descripcion = mantenimiento.Descripcion.Trim(),
            mantenimiento.Costo,
            mantenimiento.EstadoRegistro
        });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<MantenimientoResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<MantenimientoResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.mantenimiento
        SET estado_registro = 'I'
        WHERE id_mantenimiento = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new { Id = id });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<MantenimientoResponse>(
            SelectPorIdSql, new { Id = id });
    }
}