using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using ActivosFijos.Api.Security;
using ActivosFijos.Api.Services;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ActivosFijos.Api.Controllers;

[ApiController]
[Route("api/auth")]

public sealed class AuthController(    ApiClientRepository clients,    IPasswordHasher<ApiClientResponse> passwordHasher,    TokenIssuer tokenIssuer) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("token")]
    [Consumes("application/x-www-form-urlencoded")]
    public async Task<IActionResult> CrearToken([FromForm] TokenRequest request)
    {
        if (!string.Equals(
                request.GrantType,
                "client_credentials",
                StringComparison.Ordinal))
        {
            return BadRequest(new ApiResponse<TokenResponse>(
                false, "El grant_type debe ser client_credentials.", null));
        }

        var cliente =            await clients.ObtenerParaAutenticacionAsync(request.ClientId);

        if (cliente is null ||
            (cliente.FechaExpiracion.HasValue &&
             cliente.FechaExpiracion.Value <= DateTime.UtcNow))
        {
            return Unauthorized(new ApiResponse<TokenResponse>(                false, "Credenciales inválidas o expiradas.", null));
        }

        var clienteParaVerificacion = new ApiClientResponse(
            cliente.IdApiClient,
            cliente.ClientId,
            cliente.Nombre,
            cliente.FechaExpiracion,
            cliente.FechaRegistro,
            cliente.EstadoRegistro);

        var verificacion = passwordHasher.VerifyHashedPassword(
            clienteParaVerificacion,
            cliente.ClientSecretHash,
            request.ClientSecret);

        if (verificacion == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new ApiResponse<TokenResponse>(
                false, "Credenciales inválidas o expiradas.", null));
        }

        var scopesSolicitados = request.Scope
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        if (scopesSolicitados.Length == 0 ||
            scopesSolicitados.Except(
                cliente.Scopes,
                StringComparer.Ordinal).Any())
        {
            return BadRequest(new ApiResponse<TokenResponse>(
                false, "El cliente no tiene autorización para esos scopes.", null));
        }

        var token = tokenIssuer.Crear(
            cliente.ClientId,
            scopesSolicitados);

        return Ok(new ApiResponse<TokenResponse>(
            true,
            "Token generado correctamente.",
            token));
    }
}