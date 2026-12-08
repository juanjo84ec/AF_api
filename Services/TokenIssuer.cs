using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using ActivosFijos.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace ActivosFijos.Api.Services;

public sealed class TokenIssuer(
    string issuer,
    string audience,
    SymmetricSecurityKey signingKey)
{
    public TokenResponse Crear(string clientId, IReadOnlyCollection<string> scopes)
    {
        var ahora = DateTime.UtcNow;
        var expiracion = ahora.AddMinutes(15);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, clientId),
            new Claim("client_id", clientId),
            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString("N")),
            new Claim("scope", string.Join(' ', scopes))
        };

        var credentials = new SigningCredentials(
            signingKey,
            SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            ahora,
            expiracion,
            credentials);

        var accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);

        return new TokenResponse(
            accessToken,
            "Bearer",
            900,
            string.Join(' ', scopes));
    }
}