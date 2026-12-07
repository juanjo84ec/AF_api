using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Dapper;
using Microsoft.AspNetCore.Identity;

namespace ActivosFijos.Api.Data;

public sealed class UsuarioRepository(    SqlConnectionFactory connectionFactory,    IPasswordHasher<UsuarioResponse> passwordHasher)
{
    public async Task<IReadOnlyList<UsuarioResponse>> ObtenerTodosAsync()
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
            SELECT id_usuario AS IdUsuario,
                   usuario AS Usuario,
                   fecha_registro AS FechaRegistro,
                   estado_registro AS EstadoRegistro
            FROM dbo.usuario
            ORDER BY usuario;
            """;

        var usuarios = await connection.QueryAsync<UsuarioResponse>(sql);

        return usuarios.AsList();
    }
    private const string SelectPorIdSql = """
    SELECT id_usuario AS IdUsuario,
           usuario AS Usuario,
           fecha_registro AS FechaRegistro,
           estado_registro AS EstadoRegistro
    FROM dbo.usuario
    WHERE id_usuario = @Id;
    """;

    public async Task<UsuarioResponse> CrearAsync(UsuarioRequest request)
    {
        await using var connection = connectionFactory.Create();

        var usuario = new UsuarioResponse(
            0, request.Usuario.Trim(), DateTime.UtcNow, request.EstadoRegistro);

        var passwordHash =
            passwordHasher.HashPassword(usuario, request.Password!);

        const string insertSql = """
        INSERT INTO dbo.usuario (usuario, password_hash, estado_registro)
        OUTPUT INSERTED.id_usuario
        VALUES (@Usuario, @PasswordHash, @EstadoRegistro);
        """;

        var id = await connection.ExecuteScalarAsync<int>(insertSql, new
        {
            Usuario = request.Usuario.Trim(),
            PasswordHash = passwordHash,
            request.EstadoRegistro
        });

        return await connection.QuerySingleAsync<UsuarioResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<UsuarioResponse?> ActualizarAsync(
        int id,
        UsuarioRequest request)
    {
        await using var connection = connectionFactory.Create();

        var usuario = new UsuarioResponse(
            id, request.Usuario.Trim(), DateTime.UtcNow, request.EstadoRegistro);

        var passwordHash = string.IsNullOrWhiteSpace(request.Password)
            ? null
            : passwordHasher.HashPassword(usuario, request.Password);

        const string sql = """
        UPDATE dbo.usuario
        SET usuario = @Usuario,
            estado_registro = @EstadoRegistro,
            password_hash = COALESCE(@PasswordHash, password_hash)
        WHERE id_usuario = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            Usuario = request.Usuario.Trim(),
            request.EstadoRegistro,
            PasswordHash = passwordHash
        });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<UsuarioResponse>(
            SelectPorIdSql, new { Id = id });
    }

    public async Task<UsuarioResponse?> EliminarLogicoAsync(int id)
    {
        await using var connection = connectionFactory.Create();

        const string sql = """
        UPDATE dbo.usuario
        SET estado_registro = 'I'
        WHERE id_usuario = @Id;
        """;

        var filas = await connection.ExecuteAsync(sql, new { Id = id });

        if (filas == 0)
            return null;

        return await connection.QuerySingleAsync<UsuarioResponse>(
            SelectPorIdSql, new { Id = id });
    }
}