using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/asignaciones")]
public sealed class AsignacionController(
    AsignacionRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var asignaciones = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<AsignacionResponse>>(
            true, "Asignaciones consultadas correctamente.", asignaciones));
    }
    [HttpPost]
    public async Task<IActionResult> Crear(AsignacionRequest asignacion)
    {
        if (asignacion.FechaDevolucion < asignacion.FechaEntrega)
        {
            return BadRequest(new ApiResponse<AsignacionResponse>(
                false, "La devolución no puede ser anterior a la entrega.", null));
        }

        try
        {
            var creada = await repository.CrearAsync(asignacion);

            return StatusCode(
                StatusCodes.Status201Created,
                new ApiResponse<AsignacionResponse>(
                    true, "Asignación creada correctamente.", creada));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ApiResponse<AsignacionResponse>(
                false, ex.Message, null));
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new ApiResponse<AsignacionResponse>(
                false, "El equipo, usuario u oficina indicado no existe.", null));
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        AsignacionRequest asignacion)
    {
        if (asignacion.FechaDevolucion < asignacion.FechaEntrega)
        {
            return BadRequest(new ApiResponse<AsignacionResponse>(
                false, "La devolución no puede ser anterior a la entrega.", null));
        }

        try
        {
            var actualizada = await repository.ActualizarAsync(id, asignacion);

            if (actualizada is null)
            {
                return NotFound(new ApiResponse<AsignacionResponse>(
                    false, "No se encontró la asignación.", null));
            }

            return Ok(new ApiResponse<AsignacionResponse>(
                true, "Asignación actualizada correctamente.", actualizada));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ApiResponse<AsignacionResponse>(
                false, ex.Message, null));
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new ApiResponse<AsignacionResponse>(
                false, "El equipo, usuario u oficina indicado no existe.", null));
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminada = await repository.EliminarLogicoAsync(id);

        if (eliminada is null)
        {
            return NotFound(new ApiResponse<AsignacionResponse>(
                false, "No se encontró la asignación.", null));
        }

        return Ok(new ApiResponse<AsignacionResponse>(
            true, "Asignación desactivada correctamente.", eliminada));
    }
}