using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;

namespace ActivosFijos.Api.Data;

public sealed class AsignacionRepository(SqlConnectionFactory connectionFactory)
{
    public async Task<IReadOnlyList<AsignacionResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT a.id_asignacion AS IdAsignacion,
                   a.id_equipo AS IdEquipo,
                   e.nombre AS Nombre,
                   a.id_usuario AS IdUsuario,
                   u.usuario AS Usuario,
                   a.id_oficina AS IdOficina,
                   o.nombre AS Oficina,
                   a.fecha_entrega AS FechaEntrega,
                   a.fecha_devolucion AS FechaDevolucion,
                   a.fecha_registro AS FechaRegistro,
                   a.estado_registro AS EstadoRegistro
            FROM dbo.asignacion_equipo AS a
            INNER JOIN dbo.equipo AS e ON e.id_equipo = a.id_equipo
            INNER JOIN dbo.usuario AS u ON u.id_usuario = a.id_usuario
            INNER JOIN dbo.oficina AS o ON o.id_oficina = a.id_oficina
            ORDER BY a.id_asignacion DESC;
            """;

        var asignaciones =
            await connection.QueryAsync<AsignacionResponse>(sql);

        return asignaciones.AsList();

    }
    private const string SelectPorIdSql = """
    SELECT a.id_asignacion AS IdAsignacion,
           a.id_equipo AS IdEquipo,
           e.nombre AS Nombre,
           a.id_usuario AS IdUsuario,
           u.usuario AS Usuario,
           a.id_oficina AS IdOficina,
           o.nombre AS Oficina,
           a.fecha_entrega AS FechaEntrega,
           a.fecha_devolucion AS FechaDevolucion,
           a.fecha_registro AS FechaRegistro,
           a.estado_registro AS EstadoRegistro
    FROM dbo.asignacion_equipo AS a
    INNER JOIN dbo.equipo AS e ON e.id_equipo = a.id_equipo
    INNER JOIN dbo.usuario AS u ON u.id_usuario = a.id_usuario
    INNER JOIN dbo.oficina AS o ON o.id_oficina = a.id_oficina
    WHERE a.id_asignacion = @Id;
    """;

    public async Task<AsignacionResponse> CrearAsync(AsignacionRequest asignacion)
    {
        await using var connection = connectionFactory.Create();

        if (asignacion.FechaDevolucion is null)
        {
            var abierta = await connection.ExecuteScalarAsync<int>("""
            SELECT COUNT(1)
            FROM dbo.asignacion_equipo
            WHERE id_equipo = @IdEquipo
              AND estado_registro = 'A'
              AND fecha_devolucion IS NULL;
            """, new { asignacion.IdEquipo });

            if (abierta > 0)
                throw new InvalidOperationException(
                    "El equipo ya tiene una asignación abierta.");
        }

        const string insertSql = """
        INSERT INTO dbo.asignacion_equipo
            (id_equipo, id_usuario, id_oficina, fecha_entrega,
             fecha_devolucion, estado_registro)
        OUTPUT INSERTED.id_asignacion
        VALUES
            (@IdEquipo, @IdUsuario, @IdOficina, @FechaEntrega,
             @FechaDevolucion,
             CASE WHEN @FechaDevolucion IS NULL THEN 'A' ELSE 'I' END);
        """;

        var id = await connection.ExecuteScalarAsync<int>(
            insertSql, asignacion);

        return await connection.QuerySingleAsync<AsignacionResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<AsignacionResponse?> ActualizarAsync(
        int id,
        AsignacionRequest asignacion)
    {
        await using var connection = connectionFactory.Create();

        if (asignacion.FechaDevolucion is null)
        {
            var abierta = await connection.ExecuteScalarAsync<int>("""
            SELECT COUNT(1)
            FROM dbo.asignacion_equipo
            WHERE id_equipo = @IdEquipo
              AND id_asignacion <> @Id
              AND estado_registro = 'A'
              AND fecha_devolucion IS NULL;
            """, new { Id = id, asignacion.IdEquipo });

            if (abierta > 0)
                throw new InvalidOperationException(
                    "El equipo ya tiene otra asignación abierta.");
        }

        const string sql = """
        UPDATE dbo.asignacion_equipo
        SET id_equipo = @IdEquipo,
            id_usuario = @IdUsuario,
            id_oficina = @IdOficina,
            fecha_entrega = @FechaEntrega,
            fecha_devolucion = @FechaDevolucion,
            estado_registro =
                CASE WHEN @FechaDevolucion IS NULL THEN 'A' ELSE 'I' END
        WHERE id_asignacion = @Id;
        """;

        var parametros = new
        {
            Id = id,
            asignacion.IdEquipo,
            asignacion.IdUsuario,
            asignacion.IdOficina,
            asignacion.FechaEntrega,
            asignacion.FechaDevolucion
        };

        var filas = await connection.ExecuteAsync(sql, parametros);

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<AsignacionResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<AsignacionResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.asignacion_equipo
        SET estado_registro = 'I'
        WHERE id_asignacion = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new { Id = id });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<AsignacionResponse>(
            SelectPorIdSql, new { Id = id });
    }
}
