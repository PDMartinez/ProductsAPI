
// 1. Los using: importar espacios de nombres
using System.Text.Json.Serialization;
using ProductsAPI.Api.Endpoints;
using ProductsAPI.Api.ExceptionHandling;
using ProductsAPI.Application;
using ProductsAPI.Infrastructure;
using Scalar.AspNetCore;

// 2. Crear el Builder
var builder = WebApplication.CreateBuilder(args);

// 3. Configuración de JSON
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// 4. Configuración de OpenAPI y manejo de errores
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// 5. Composition Root
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// 6. Construir la aplicación
var app = builder.Build();

// 7. Configurar el manejo global de excepciones
app.UseExceptionHandler();

// 8. Configuración del entorno de desarrollo
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// 9. Registrar los endpoints
app.MapProductsEndpoints();

// 10. Iniciar el servidor
app.Run();
