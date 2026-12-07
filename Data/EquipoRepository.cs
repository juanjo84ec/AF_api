using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;

namespace ActivosFijos.Api.Data;

public sealed class EquipoRepository(SqlConnectionFactory connectionFactory)
{
    public async Task<IReadOnlyList<EquipoResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT e.id_equipo AS IdEquipo,
                   e.id_categoria AS IdCategoria,
                   c.nombre AS Categoria,
                   e.id_fabricante AS IdFabricante,
                   f.nombre AS Fabricante,
                   e.nombre AS Nombre,
                   e.codigo_barras AS CodigoBarras,
                   e.numero_serie AS NumeroSerie,
                   e.estado_salida AS EstadoSalida,
                   e.fecha_registro AS FechaRegistro,
                   e.estado_registro AS EstadoRegistro
            FROM dbo.equipo AS e
            INNER JOIN dbo.categoria_equipo AS c
                ON c.id_categoria = e.id_categoria
            INNER JOIN dbo.fabricante AS f
                ON f.id_fabricante = e.id_fabricante
            ORDER BY e.nombre;
            """;

        var equipos = await connection.QueryAsync<EquipoResponse>(sql);

        return equipos.AsList();
    }
    private const string SelectPorIdSql = """
    SELECT e.id_equipo AS IdEquipo,
           e.id_categoria AS IdCategoria,
           c.nombre AS Categoria,
           e.id_fabricante AS IdFabricante,
           f.nombre AS Fabricante,
           e.nombre AS Nombre,
           e.codigo_barras AS CodigoBarras,
           e.numero_serie AS NumeroSerie,
           e.estado_salida AS EstadoSalida,
           e.fecha_registro AS FechaRegistro,
           e.estado_registro AS EstadoRegistro
    FROM dbo.equipo AS e
    INNER JOIN dbo.categoria_equipo AS c
        ON c.id_categoria = e.id_categoria
    INNER JOIN dbo.fabricante AS f
        ON f.id_fabricante = e.id_fabricante
    WHERE e.id_equipo = @Id;
    """;

    public async Task<EquipoResponse> CrearAsync(EquipoRequest equipo)
    {
        await using var connection = connectionFactory.Create();

        const string insertSql = """
        INSERT INTO dbo.equipo
            (id_categoria, id_fabricante, codigo_patrimonial,
             codigo_barras, numero_serie, estado_salida, estado_registro)
        OUTPUT INSERTED.id_equipo
        VALUES
            (@IdCategoria, @IdFabricante, @Nombre,
             @CodigoBarras, @NumeroSerie, @EstadoSalida, @EstadoRegistro);
        """;

        var id = await connection.ExecuteScalarAsync<int>(insertSql, new
        {
            equipo.IdCategoria,
            equipo.IdFabricante,
            Nombre = equipo.Nombre.Trim(),
            CodigoBarras = equipo.CodigoBarras.Trim(),
            NumeroSerie = equipo.NumeroSerie?.Trim(),
            equipo.EstadoSalida,
            equipo.EstadoRegistro
        });

        return await connection.QuerySingleAsync<EquipoResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<EquipoResponse?> ActualizarAsync(int id, EquipoRequest equipo)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.equipo
        SET id_categoria = @IdCategoria,
            id_fabricante = @IdFabricante,
            nombre = @Nombre,
            codigo_barras = @CodigoBarras,
            numero_serie = @NumeroSerie,
            estado_salida = @EstadoSalida,
            estado_registro = @EstadoRegistro
        WHERE id_equipo = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            equipo.IdCategoria,
            equipo.IdFabricante,
            Nombre = equipo.Nombre.Trim(),
            CodigoBarras = equipo.CodigoBarras.Trim(),
            NumeroSerie = equipo.NumeroSerie?.Trim(),
            equipo.EstadoSalida,
            equipo.EstadoRegistro
        });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<EquipoResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<EquipoResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.equipo
        SET estado_registro = 'I'
        WHERE id_equipo = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new { Id = id });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<EquipoResponse>(
            SelectPorIdSql, new { Id = id });
    }
}