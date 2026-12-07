using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
public sealed class UsuarioController(UsuarioRepository repository)
    : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var usuarios = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<UsuarioResponse>>(
            true, "Usuarios consultados correctamente.", usuarios));
    }
    [HttpPost]
    public async Task<IActionResult> Crear(UsuarioRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest(new ApiResponse<UsuarioResponse>(
                false, "La contraseña es obligatoria al crear un usuario.", null));
        }

        try
        {
            var creado = await repository.CrearAsync(request);

            return StatusCode(
                StatusCodes.Status201Created,
                new ApiResponse<UsuarioResponse>(
                    true, "Usuario creado correctamente.", creado));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Conflict(new ApiResponse<UsuarioResponse>(
                false, "Ya existe un usuario con ese nombre.", null));
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, UsuarioRequest request)
    {
        try
        {
            var actualizado = await repository.ActualizarAsync(id, request);

            if (actualizado is null)
            {
                return NotFound(new ApiResponse<UsuarioResponse>(
                    false, "No se encontró el usuario.", null));
            }

            return Ok(new ApiResponse<UsuarioResponse>(
                true, "Usuario actualizado correctamente.", actualizado));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Conflict(new ApiResponse<UsuarioResponse>(
                false, "Ya existe un usuario con ese nombre.", null));
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await repository.EliminarLogicoAsync(id);

        if (eliminado is null)
        {
            return NotFound(new ApiResponse<UsuarioResponse>(
                false, "No se encontró el usuario.", null));
        }

        return Ok(new ApiResponse<UsuarioResponse>(
            true, "Usuario desactivado correctamente.", eliminado));
    }
}