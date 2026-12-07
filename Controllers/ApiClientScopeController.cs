using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/clientes-api/permisos")]
public sealed class ApiClientScopeController(
    ApiClientScopeRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var relaciones = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<ApiClientScopeResponse>>(
            true,
            "Permisos de clientes consultados correctamente.",
            relaciones));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(ApiClientScopeRequest request)
    {
        try
        {
            var creada = await repository.CrearAsync(request);

            return StatusCode(
                StatusCodes.Status201Created,
                new ApiResponse<ApiClientScopeResponse>(
                    true,
                    "Permiso asignado al cliente correctamente.",
                    creada));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Conflict(new ApiResponse<ApiClientScopeResponse>(
                false,
                "Ese permiso ya está asignado a ese cliente.",
                null));
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new ApiResponse<ApiClientScopeResponse>(
                false,
                "El cliente de API o el permiso indicado no existe.",
                null));
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        ApiClientScopeRequest request)
    {
        try
        {
            var actualizada =
                await repository.ActualizarAsync(id, request);

            if (actualizada is null)
            {
                return NotFound(new ApiResponse<ApiClientScopeResponse>(
                    false,
                    "No se encontró la asignación del permiso.",
                    null));
            }

            return Ok(new ApiResponse<ApiClientScopeResponse>(
                true,
                "Asignación de permiso actualizada correctamente.",
                actualizada));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Conflict(new ApiResponse<ApiClientScopeResponse>(
                false,
                "Ese permiso ya está asignado a ese cliente.",
                null));
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new ApiResponse<ApiClientScopeResponse>(
                false,
                "El cliente de API o el permiso indicado no existe.",
                null));
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminada =
            await repository.EliminarLogicoAsync(id);

        if (eliminada is null)
        {
            return NotFound(new ApiResponse<ApiClientScopeResponse>(
                false,
                "No se encontró la asignación del permiso.",
                null));
        }

        return Ok(new ApiResponse<ApiClientScopeResponse>(
            true,
            "Permiso retirado del cliente correctamente.",
            eliminada));
    }
}