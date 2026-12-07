using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/oficinas")]
public sealed class OficinaController(OficinaRepository repository) : ControllerBase
{
    [HttpGet]

    public async Task<IActionResult> ObtenerTodos()
    {
        var oficinas = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<OficinaResponse>>(
            true,
            "Oficinas consultadas correctamente.",
            oficinas
        ));
    }
    [HttpPost]
    public async Task<IActionResult> Crear(OficinaRequest oficina)
    {
        try
        {
            var creada = await repository.CrearAsync(oficina);

            return StatusCode(
                StatusCodes.Status201Created,
                new ApiResponse<OficinaResponse>(
                    true,
                    "Oficina creada correctamente.",
                    creada));
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new ApiResponse<OficinaResponse>(
                false,
                "El campus indicado no existe.",
                null));
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        OficinaRequest oficina)
    {
        try
        {
            var actualizada = await repository.ActualizarAsync(id, oficina);

            if (actualizada is null)
            {
                return NotFound(new ApiResponse<OficinaResponse>(
                    false,
                    "No se encontró la oficina.",
                    null));
            }

            return Ok(new ApiResponse<OficinaResponse>(
                true,
                "Oficina actualizada correctamente.",
                actualizada));
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return BadRequest(new ApiResponse<OficinaResponse>(
                false,
                "El campus indicado no existe.",
                null));
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminada = await repository.EliminarLogicoAsync(id);

        if (eliminada is null)
        {
            return NotFound(new ApiResponse<OficinaResponse>(
                false,
                "No se encontró la oficina.",
                null));
        }

        return Ok(new ApiResponse<OficinaResponse>(
            true,
            "Oficina desactivada correctamente.",
            eliminada));
    }
}