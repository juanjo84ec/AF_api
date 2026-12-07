using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/clientes-api")]
public sealed class ApiClientController(
    ApiClientRepository repository,
    IPasswordHasher<ApiClientResponse> passwordHasher) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ObtenerTodos()
    {
        var clientes = await repository.ObtenerTodosAsync();

        return Ok(new ApiResponse<IReadOnlyList<ApiClientResponse>>(
            true,
            "Clientes de API consultados correctamente.",
            clientes));
    }

    [HttpPost]
    public async Task<IActionResult> Crear(ApiClientRequest request)
    {
        var clientId = "af_" + Guid.NewGuid().ToString("N");

        var secret = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(36))
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');

        var clienteParaHash = new ApiClientResponse(
            0,
            clientId,
            request.Nombre,
            request.FechaExpiracion,
            DateTime.UtcNow,
            request.EstadoRegistro);

        var secretHash =
            passwordHasher.HashPassword(clienteParaHash, secret);

        var creado = await repository.CrearAsync(
            clientId,
            secretHash,
            request);

        return StatusCode(
            StatusCodes.Status201Created,
            new ApiResponse<object>(
                true,
                "Cliente creado. Guarda el secreto; solo se muestra una vez.",
                new
                {
                    cliente = creado,
                    clientSecret = secret
                }));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Actualizar(
        int id,
        ApiClientRequest request)
    {
        var actualizado = await repository.ActualizarAsync(id, request);

        if (actualizado is null)
        {
            return NotFound(new ApiResponse<ApiClientResponse>(
                false,
                "No se encontró el cliente de API.",
                null));
        }

        return Ok(new ApiResponse<ApiClientResponse>(
            true,
            "Cliente de API actualizado correctamente.",
            actualizado));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminado = await repository.EliminarLogicoAsync(id);

        if (eliminado is null)
        {
            return NotFound(new ApiResponse<ApiClientResponse>(
                false,
                "No se encontró el cliente de API.",
                null));
        }

        return Ok(new ApiResponse<ApiClientResponse>(
            true,
            "Cliente de API desactivado correctamente.",
            eliminado));
    }
}