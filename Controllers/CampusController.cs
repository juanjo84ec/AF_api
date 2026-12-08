using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using ActivosFijos.Api.Security;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/campus")]
public sealed class CampusController(CampusRepository repository) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = ScopePolicies.CatalogsRead)]
    public async Task<IActionResult> ObtenerTodos()
    {
        var campus = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<CampusResponse>>(
            true,
            "Campus consultados correctamente.",
            campus
        ));
    }

    [HttpPost]
    [Authorize(Policy = ScopePolicies.CatalogsWrite)]

    public async Task<IActionResult> Crear(CampusCreateRequest campus)
    {
        var creado = await repository.CrearAsync(campus);

        return StatusCode(
            StatusCodes.Status201Created,
            new ApiResponse<CampusResponse>(
                true,
                "Campus creado correctamente.",
                creado
            ));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        CampusCreateRequest campus)
    {
        var actualizado = await repository.ActualizarAsync(id, campus);

        if (actualizado is null)
        {
            return NotFound(new ApiResponse<CampusResponse>(
                false,
                "No se encontró el campus.",
                null
            ));
        }

        return Ok(new ApiResponse<CampusResponse>(
            true,
            "Campus actualizado correctamente.",
            actualizado
        ));
    }
    [HttpDelete("{id:int}")]
    [Authorize(Policy = ScopePolicies.CatalogsWrite)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await repository.EliminarLogicoAsync(id);

        if (eliminado is null)
        {
            return NotFound(new ApiResponse<CampusResponse>(
                false, "No se encontró el campus.", null));
        }

        return Ok(new ApiResponse<CampusResponse>(
            true, "Campus desactivado correctamente.", eliminado));
    }
}