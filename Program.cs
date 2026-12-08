using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using ActivosFijos.Api.Security;
using ActivosFijos.Api.Services;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Lee la clave que guardaste en User Secrets.
var signingKeyText = builder.Configuration["Jwt:SigningKey"];

if (string.IsNullOrWhiteSpace(signingKeyText))
{
    throw new InvalidOperationException(
        "Falta configurar Jwt:SigningKey en User Secrets.");
}

byte[] keyBytes;

try
{
    keyBytes = Convert.FromBase64String(signingKeyText);
}
catch (FormatException ex)
{
    throw new InvalidOperationException(
        "Jwt:SigningKey debe ser una clave Base64 válida.", ex);
}

if (keyBytes.Length < 32)
{
    throw new InvalidOperationException(
        "Jwt:SigningKey debe tener al menos 32 bytes.");
}

var issuer = builder.Configuration["Jwt:Issuer"] ?? "ActivosFijos.Api";
var audience = builder.Configuration["Jwt:Audience"] ?? "ActivosFijos.Clientes";
var signingKey = new SymmetricSecurityKey(keyBytes);

builder.Services.AddControllers();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });

   var scopes = new[]
{
    ScopePolicies.DashboardRead,
    ScopePolicies.AssetsRead,
    ScopePolicies.AssetsWrite,
    ScopePolicies.AssignmentsRead,
    ScopePolicies.AssignmentsWrite,
    ScopePolicies.MaintenanceRead,
    ScopePolicies.MaintenanceWrite,
    ScopePolicies.CatalogsRead,
    ScopePolicies.CatalogsWrite,
    ScopePolicies.UsersRead,
    ScopePolicies.UsersWrite,
    ScopePolicies.SecurityRead,
    ScopePolicies.SecurityWrite
};


builder.Services.AddAuthorization(options =>
{
    foreach (var scope in scopes)
    {
        options.AddPolicy(scope, policy =>
            policy.RequireAuthenticatedUser()
                .RequireAssertion(context =>
                    context.User.FindAll("scope")
                        .SelectMany(claim => claim.Value.Split(
                            ' ',
                            StringSplitOptions.RemoveEmptyEntries))
                        .Contains(scope, StringComparer.Ordinal)));
    }
});

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errores = context.ModelState
            .Where(item => item.Value?.Errors.Count > 0)
            .ToDictionary(
                item => item.Key,
                item => item.Value!.Errors
                    .Select(error => error.ErrorMessage)
                    .ToArray());

        var respuesta = new ApiResponse<object>(
            false,
            "La solicitud contiene errores de validación.",
            null,
            errores);

        return new BadRequestObjectResult(respuesta);
    };
});

builder.Services.AddEndpointsApiExplorer();
//cnfiguramos token para el swagger
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingresa el access token JWT."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

builder.Services.AddScoped<SqlConnectionFactory>();
builder.Services.AddScoped<CampusRepository>();
builder.Services.AddScoped<OficinaRepository>();
builder.Services.AddScoped<CategoriaRepository>();
builder.Services.AddScoped<FabricanteRepository>();
builder.Services.AddScoped<EquipoRepository>();
builder.Services.AddScoped<MantenimientoRepository>();
builder.Services.AddScoped<AsignacionRepository>();
builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<ApiScopeRepository>();
builder.Services.AddScoped<ApiClientRepository>();
builder.Services.AddScoped<ApiClientScopeRepository>();

builder.Services.AddScoped<
    IPasswordHasher<UsuarioResponse>,
    PasswordHasher<UsuarioResponse>>();

builder.Services.AddScoped<
    IPasswordHasher<ApiClientResponse>,
    PasswordHasher<ApiClientResponse>>();

builder.Services.AddSingleton(
    new TokenIssuer(issuer, audience, signingKey));

var app = builder.Build();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exception = context.Features
            .Get<IExceptionHandlerFeature>()?.Error;

        var logger = context.RequestServices
            .GetRequiredService<ILogger<Program>>();

        logger.LogError(exception, "Error interno al procesar la solicitud.");

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        await context.Response.WriteAsJsonAsync(
            new ApiResponse<object>(
                false,
                "Ocurrió un error interno.",
                null));
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();