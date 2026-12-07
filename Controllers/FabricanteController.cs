using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Mvc;


namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/fabricantes")]
public sealed class FabricanteController(FabricanteRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var fabricantes = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<FabricanteResponse>>(
            true, "Fabricantes consultados correctamente.", fabricantes));
    }
    [HttpPost]
    public async Task<IActionResult> Crear(FabricanteRequest fabricante)
    {
        var creado = await repository.CrearAsync(fabricante);

        return StatusCode(
            StatusCodes.Status201Created,
            new ApiResponse<FabricanteResponse>(
                true, "Fabricante creado correctamente.", creado));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        FabricanteRequest fabricante)
    {
        var actualizado = await repository.ActualizarAsync(id, fabricante);

        if (actualizado is null)
        {
            return NotFound(new ApiResponse<FabricanteResponse>(
                false, "No se encontró el fabricante.", null));
        }

        return Ok(new ApiResponse<FabricanteResponse>(
            true, "Fabricante actualizado correctamente.", actualizado));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await repository.EliminarLogicoAsync(id);

        if (eliminado is null)
        {
            return NotFound(new ApiResponse<FabricanteResponse>(
                false, "No se encontró el fabricante.", null));
        }

        return Ok(new ApiResponse<FabricanteResponse>(
            true, "Fabricante desactivado correctamente.", eliminado));
    }
}