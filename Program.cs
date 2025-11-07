using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.OpenApi.Models;
using CongresoTicsBackend.Data;
using CongresoTicsBackend.Models;

var builder = WebApplication.CreateBuilder(args);

// ========== CORS ==========
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(
                "https://farmacia.ngrok.app", // 👈 frontend en ngrok
                "http://localhost:5173",      // 👈 frontend local
                "https://localhost:5173"
            )
            .AllowAnyMethod()
            .AllowAnyHeader();
        // .AllowCredentials(); // solo si usas cookies / auth
    });
});

// ========== EF Core ==========
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ========== Swagger ==========
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Congreso TIC's API",
        Version = "v1",
        Description = "API para la gestión del Congreso de Tecnologías de la Información"
    });
});

builder.Services.AddControllers();

var app = builder.Build();

// Encabezados para trabajar bien detrás de ngrok
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedFor
});

// 👇 MUY IMPORTANTE: usar la política correcta
app.UseCors("AllowFrontend");

// Archivos estáticos (si los usas)
app.UseStaticFiles();

// Swagger UI
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Congreso TIC's API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

// Endpoint de prueba
app.MapGet("/ping", () => Results.Ok(new { ok = true, time = DateTime.UtcNow }));

app.Run();
