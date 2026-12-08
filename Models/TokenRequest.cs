using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace ActivosFijos.Api.Models;

public sealed class TokenRequest
{
    [Required]
    [FromForm(Name = "grant_type")]
    public string GrantType { get; init; } = string.Empty;

    [Required]
    [FromForm(Name = "client_id")]
    public string ClientId { get; init; } = string.Empty;

    [Required]
    [FromForm(Name = "client_secret")]
    public string ClientSecret { get; init; } = string.Empty;

    [Required]
    [FromForm(Name = "scope")]
    public string Scope { get; init; } = string.Empty;
}