using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Mvc;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/categorias")]
public sealed class CategoriaController(CategoriaRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var categorias = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<CategoriaResponse>>(
            true, "Categorías consultadas correctamente.", categorias));
    }
    [HttpPost]
    public async Task<IActionResult> Crear(CategoriaRequest categoria)
    {
        var creada = await repository.CrearAsync(categoria);

        return StatusCode(
            StatusCodes.Status201Created,
            new ApiResponse<CategoriaResponse>(
                true, "Categoría creada correctamente.", creada));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        CategoriaRequest categoria)
    {
        var actualizada = await repository.ActualizarAsync(id, categoria);

        if (actualizada is null)
        {
            return NotFound(new ApiResponse<CategoriaResponse>(
                false, "No se encontró la categoría.", null));
        }

        return Ok(new ApiResponse<CategoriaResponse>(
            true, "Categoría actualizada correctamente.", actualizada));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminada = await repository.EliminarLogicoAsync(id);

        if (eliminada is null)
        {
            return NotFound(new ApiResponse<CategoriaResponse>(
                false, "No se encontró la categoría.", null));
        }

        return Ok(new ApiResponse<CategoriaResponse>(
            true, "Categoría desactivada correctamente.", eliminada));
    }
}