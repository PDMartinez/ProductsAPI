
using System.Text.Json.Serialization;
using ProductsAPI.Api.Endpoints;
using ProductsAPI.Api.ExceptionHandling;
using ProductsAPI.Api.Logging;
using ProductsAPI.Api.Middleware;
using ProductsAPI.Application;
using ProductsAPI.Application.Products;
using ProductsAPI.Infrastructure;
using Scalar.AspNetCore;
using Serilog;

// Logger de arranque: captura errores antes de que exista el host.
Log.Logger = SerilogConfiguration.CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Serilog reemplaza al proveedor de logging por defecto.
    builder.Host.UseSerilog((context, _, logger) =>
        SerilogConfiguration.Configure(
            logger,
            context.Configuration,
            context.HostingEnvironment));

    // Configuración JSON.
    builder.Services.ConfigureHttpJsonOptions(o =>
        o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

    // OpenAPI y manejo global de excepciones.
    builder.Services.AddOpenApi();
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

    // Composition Root.
    var minimumStock = builder.Configuration.GetValue<int?>(
        $"{ProductSettings.SectionName}:{nameof(ProductSettings.MinimumStock)}")
        ?? ProductSettings.DefaultMinimumStock;

    builder.Services.AddApplication(new ProductSettings(minimumStock));
    builder.Services.AddInfrastructure(builder.Configuration);

    var app = builder.Build();

    // El middleware debe ejecutarse antes del manejador de excepciones.
    app.UseMiddleware<RequestLoggingMiddleware>();
    app.UseExceptionHandler();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference();
    }

    app.MapProductsEndpoints();

    Log.Information(
        "Iniciando {Application} en entorno {Environment}",
        SerilogConfiguration.ApplicationName,
        app.Environment.EnvironmentName);

    app.Run();
    return 0;
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "La aplicacion termino inesperadamente durante el arranque");
    return 1;
}
finally
{
    // Vacía los buffers de los sinks asíncronos antes de salir.
    Log.CloseAndFlush();
}
