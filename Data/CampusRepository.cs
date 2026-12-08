using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;

namespace ActivosFijos.Api.Data;

public sealed class CampusRepository(SqlConnectionFactory connectionFactory)
{
    public async Task<IReadOnlyList<CampusResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT id_campus AS IdCampus,
                   nombre AS Nombre,
                   fecha_registro AS FechaRegistro,
                   estado_registro AS EstadoRegistro
            FROM dbo.campus
            ORDER BY nombre;
            """;

        var campus = await connection.QueryAsync<CampusResponse>(sql);

        return campus.AsList();
    }
    public async Task<CampusResponse> CrearAsync(CampusCreateRequest campus)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        INSERT INTO dbo.campus (nombre, estado_registro)
        OUTPUT INSERTED.id_campus AS IdCampus,
               INSERTED.nombre AS Nombre,
               INSERTED.fecha_registro AS FechaRegistro,
               INSERTED.estado_registro AS EstadoRegistro
        VALUES (@Nombre, @EstadoRegistro);
        """;

        return await connection.QuerySingleAsync<CampusResponse>(
            sql,
            new
            {
                Nombre = campus.Nombre.Trim(),
                campus.EstadoRegistro
            });
    }
    public async Task<CampusResponse?> ActualizarAsync(
    int id,
    CampusCreateRequest campus)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.campus
        SET nombre = @Nombre,
            estado_registro = @EstadoRegistro
        OUTPUT INSERTED.id_campus AS IdCampus,
               INSERTED.nombre AS Nombre,
               INSERTED.fecha_registro AS FechaRegistro,
               INSERTED.estado_registro AS EstadoRegistro
        WHERE id_campus = @IdCampus;
        """;

        return await connection.QuerySingleOrDefaultAsync<CampusResponse>(
            sql,
            new
            {
                IdCampus = id,
                Nombre = campus.Nombre.Trim(),
                campus.EstadoRegistro
            });
    }
    public async Task<CampusResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.campus
        SET estado_registro = 'I'
        OUTPUT INSERTED.id_campus AS IdCampus,
               INSERTED.nombre AS Nombre,
               INSERTED.fecha_registro AS FechaRegistro,
               INSERTED.estado_registro AS EstadoRegistro
        WHERE id_campus = @Id;
        """;

        return await connection.QuerySingleOrDefaultAsync<CampusResponse>(
            sql, new { Id = id });
    }
}