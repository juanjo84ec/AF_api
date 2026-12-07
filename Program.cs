using ActivosFijos.Api.Data;
using ActivosFijos.Api.Models;
using AF_api.Models.Response;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

//una validación fallida de ApiController también tendrá exito, mensaje, datos y errores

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
                    .ToArray()
            );

        var respuesta = new ApiResponse<object>(
            false,
            "La solicitud contiene errores de validación.",
            null,
            errores
        );

        return new BadRequestObjectResult(respuesta);
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
builder.Services.AddScoped<ApiClientScopeRepository>();

builder.Services.AddScoped<IPasswordHasher<UsuarioResponse>, PasswordHasher<UsuarioResponse>>();
builder.Services.AddScoped<IPasswordHasher<ApiClientResponse>, PasswordHasher<ApiClientResponse>>();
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
                null
            )
        );
    });
});

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();