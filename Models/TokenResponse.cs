namespace ActivosFijos.Api.Models;

public sealed record TokenResponse(
    string AccessToken,
    string TokenType,
    int ExpiresIn,
    string Scope
);