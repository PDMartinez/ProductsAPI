
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ProductsAPI.Application.Abstractions.Messaging;
using ProductsAPI.Application.Behaviors;
using ProductsAPI.Application.Messaging;
using ProductsAPI.Application.Products;

namespace ProductsAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, ProductSettings productSettings)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        // Registrar la configuración del producto.
        services.AddSingleton(productSettings);

        services.AddScoped<ISender, Sender>();

        // Registra todos los handlers (commands y queries) del ensamblado.
        var handlers = assembly.GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false, IsGenericTypeDefinition: false })
            .SelectMany(t => t.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))
                .Select(i => (Service: i, Implementation: t)));

        foreach (var (service, implementation) in handlers)
            services.AddScoped(service, implementation);

        // Pipeline: el orden de registro es el orden de ejecucion.
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);

        return services;
    }
}
