using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/scopes")]
public sealed class ApiScopeController(ApiScopeRepository repository)
    : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var scopes = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<ApiScopeResponse>>(
            true,
            "Permisos consultados correctamente.",
            scopes));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(ApiScopeRequest request)
    {
        try
        {
            var creado = await repository.CrearAsync(request);

            return StatusCode(
                StatusCodes.Status201Created,
                new ApiResponse<ApiScopeResponse>(
                    true,
                    "Permiso creado correctamente.",
                    creado));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Conflict(new ApiResponse<ApiScopeResponse>(
                false,
                "Ya existe un permiso con ese código.",
                null));
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        ApiScopeRequest request)
    {
        try
        {
            var actualizado = await repository.ActualizarAsync(id, request);

            if (actualizado is null)
            {
                return NotFound(new ApiResponse<ApiScopeResponse>(
                    false,
                    "No se encontró el permiso.",
                    null));
            }

            return Ok(new ApiResponse<ApiScopeResponse>(
                true,
                "Permiso actualizado correctamente.",
                actualizado));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Conflict(new ApiResponse<ApiScopeResponse>(
                false,
                "Ya existe un permiso con ese código.",
                null));
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await repository.EliminarLogicoAsync(id);

        if (eliminado is null)
        {
            return NotFound(new ApiResponse<ApiScopeResponse>(
                false,
                "No se encontró el permiso.",
                null));
        }

        return Ok(new ApiResponse<ApiScopeResponse>(
            true,
            "Permiso desactivado correctamente.",
            eliminado));
    }
}