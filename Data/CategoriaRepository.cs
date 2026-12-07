using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;

namespace ActivosFijos.Api.Data;

public sealed class CategoriaRepository(SqlConnectionFactory connectionFactory)
{
    public async Task<IReadOnlyList<CategoriaResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT id_categoria AS IdCategoria,
                   nombre AS Nombre,
                   descripcion AS Descripcion,
                   fecha_registro AS FechaRegistro,
                   estado_registro AS EstadoRegistro
            FROM dbo.categoria_equipo
            ORDER BY nombre;
            """;

        var categorias = await connection.QueryAsync<CategoriaResponse>(sql);

        return categorias.AsList();
    }
    private const string SelectPorIdSql = """
    SELECT id_categoria AS IdCategoria,
           nombre AS Nombre,
           descripcion AS Descripcion,
           fecha_registro AS FechaRegistro,
           estado_registro AS EstadoRegistro
    FROM dbo.categoria_equipo
    WHERE id_categoria = @Id;
    """;

    public async Task<CategoriaResponse> CrearAsync(CategoriaRequest categoria)
    {
        await using var connection = connectionFactory.Create();

        const string insertSql = """
        INSERT INTO dbo.categoria_equipo
            (nombre, descripcion, estado_registro)
        OUTPUT INSERTED.id_categoria
        VALUES (@Nombre, @Descripcion, @EstadoRegistro);
        """;

        var id = await connection.ExecuteScalarAsync<int>(insertSql, new
        {
            Nombre = categoria.Nombre.Trim(),
            Descripcion = categoria.Descripcion?.Trim(),
            categoria.EstadoRegistro
        });

        return await connection.QuerySingleAsync<CategoriaResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<CategoriaResponse?> ActualizarAsync(
        int id,
        CategoriaRequest categoria)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.categoria_equipo
        SET nombre = @Nombre,
            descripcion = @Descripcion,
            estado_registro = @EstadoRegistro
        WHERE id_categoria = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            Nombre = categoria.Nombre.Trim(),
            Descripcion = categoria.Descripcion?.Trim(),
            categoria.EstadoRegistro
        });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<CategoriaResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<CategoriaResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.categoria_equipo
        SET estado_registro = 'I'
        WHERE id_categoria = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new { Id = id });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<CategoriaResponse>(
            SelectPorIdSql, new { Id = id });
    }
}