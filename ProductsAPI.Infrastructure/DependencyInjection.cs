
using ProductsAPI.Application.Abstractions.Data;
using ProductsAPI.Domain.Products;
using ProductsAPI.Infrastructure.Persistence;
using ProductsAPI.Infrastructure.ReadModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ProductsAPI.Infrastructure;

public static class DependencyInjection
{
    public const string ConnectionStringName = "BootcampDb";

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString(ConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException(
                $"Falta la cadena de conexión 'ConnectionStrings:{ConnectionStringName}'. " +
                "Configurarla en appsettings.Development.json, user-secrets o la variable de entorno " +
                $"ConnectionStrings__{ConnectionStringName}.");

        // Npgsql gestiona el Connection Pooling automáticamente.
        // EnableRetryOnFailure reintenta ante fallas transitorias.
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                npgsql => npgsql.EnableRetryOnFailure(maxRetryCount: 3)
            ));

        // Escritura
        services.AddScoped<IUnitOfWork>(
            sp => sp.GetRequiredService<AppDbContext>()
        );

        services.AddScoped<IProductRepository, ProductRepository>();

        // Lectura
        services.AddScoped<IProductsReadStore, ProductsReadStore>();

        // Proveedor de tiempo
        services.AddSingleton(TimeProvider.System);

        return services;
    }
}
