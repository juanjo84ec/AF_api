using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/equipos")]
public sealed class EquipoController(EquipoRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var equipos = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<EquipoResponse>>(
            true, "Equipos consultados correctamente.", equipos));
    }
    [HttpPost]
    public async Task<IActionResult> Crear(EquipoRequest equipo)
    {
        try
        {
            var creado = await repository.CrearAsync(equipo);

            return StatusCode(
                StatusCodes.Status201Created,
                new ApiResponse<EquipoResponse>(
                    true, "Equipo creado correctamente.", creado));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Conflict(new ApiResponse<EquipoResponse>(
                false, "El código patrimonial o el código de barras ya existe.", null));
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new ApiResponse<EquipoResponse>(
                false, "La categoría o el fabricante indicado no existe.", null));
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(int id, EquipoRequest equipo)
    {
        try
        {
            var actualizado = await repository.ActualizarAsync(id, equipo);

            if (actualizado is null)
            {
                return NotFound(new ApiResponse<EquipoResponse>(
                    false, "No se encontró el equipo.", null));
            }

            return Ok(new ApiResponse<EquipoResponse>(
                true, "Equipo actualizado correctamente.", actualizado));
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Conflict(new ApiResponse<EquipoResponse>(
                false, "El código patrimonial o el código de barras ya existe.", null));
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new ApiResponse<EquipoResponse>(
                false, "La categoría o el fabricante indicado no existe.", null));
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await repository.EliminarLogicoAsync(id);

        if (eliminado is null)
        {
            return NotFound(new ApiResponse<EquipoResponse>(
                false, "No se encontró el equipo.", null));
        }

        return Ok(new ApiResponse<EquipoResponse>(
            true, "Equipo desactivado correctamente.", eliminado));
    }
}