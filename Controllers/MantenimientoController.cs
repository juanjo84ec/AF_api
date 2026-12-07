using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/mantenimientos")]
public sealed class MantenimientoController(
    MantenimientoRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var mantenimientos = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<MantenimientoResponse>>(
            true, "Mantenimientos consultados correctamente.", mantenimientos));
    }
    [HttpPost]
    public async Task<IActionResult> Crear(MantenimientoRequest mantenimiento)
    {
        try
        {
            var creado = await repository.CrearAsync(mantenimiento);

            return StatusCode(
                StatusCodes.Status201Created,
                new ApiResponse<MantenimientoResponse>(
                    true, "Mantenimiento creado correctamente.", creado));
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new ApiResponse<MantenimientoResponse>(
                false, "El equipo indicado no existe.", null));
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        MantenimientoRequest mantenimiento)
    {
        try
        {
            var actualizado = await repository.ActualizarAsync(id, mantenimiento);

            if (actualizado is null)
            {
                return NotFound(new ApiResponse<MantenimientoResponse>(
                    false, "No se encontró el mantenimiento.", null));
            }

            return Ok(new ApiResponse<MantenimientoResponse>(
                true, "Mantenimiento actualizado correctamente.", actualizado));
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new ApiResponse<MantenimientoResponse>(
                false, "El equipo indicado no existe.", null));
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await repository.EliminarLogicoAsync(id);

        if (eliminado is null)
        {
            return NotFound(new ApiResponse<MantenimientoResponse>(
                false, "No se encontró el mantenimiento.", null));
        }

        return Ok(new ApiResponse<MantenimientoResponse>(
            true, "Mantenimiento desactivado correctamente.", eliminado));
    }
}