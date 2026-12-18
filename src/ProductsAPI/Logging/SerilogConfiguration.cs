
using System.Reflection;
using Serilog;
using Serilog.Events;

namespace ProductsAPI.Api.Logging;

/// <summary>
/// Configuración central de Serilog.
/// Destinos: consola y Seq, ambos asíncronos.
/// </summary>
public static class SerilogConfiguration
{
    public const string ApplicationName = "ProductsAPI.Api";

    private const string ConsoleTemplate =
        "[{Timestamp:HH:mm:ss.fff} {Level:u3}] {SourceContext} {Message:lj} " +
        "{{CorrelationId={CorrelationId}}}{NewLine}{Exception}";

    /// <summary>
    /// Logger inicial para capturar errores antes de construir el host.
    /// </summary>
    public static Serilog.ILogger CreateBootstrapLogger() =>
        new LoggerConfiguration()
            .MinimumLevel.Information()
            .Enrich.WithProperty("Application", ApplicationName)
            .WriteTo.Console()
            .CreateBootstrapLogger();

    public static void Configure(
        LoggerConfiguration logger,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var version = Assembly.GetEntryAssembly()?
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion?
            .Split('+')[0] ?? "unknown";

        logger
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.WithProcessId()
            .Enrich.WithProperty("Application", ApplicationName)
            .Enrich.WithProperty("Environment", environment.EnvironmentName)
            .Enrich.WithProperty("Version", version);

        // Metadatos del Pod de Kubernetes.
        AddFromEnv(logger, "PodName", "POD_NAME");
        AddFromEnv(logger, "PodNamespace", "POD_NAMESPACE");
        AddFromEnv(logger, "PodIp", "POD_IP");
        AddFromEnv(logger, "NodeName", "NODE_NAME");

        // Destino: consola.
        logger.WriteTo.Async(a =>
            a.Console(outputTemplate: ConsoleTemplate));

        // Destino: Seq.
        var seqUrl = configuration["Seq:ServerUrl"];

        if (!string.IsNullOrWhiteSpace(seqUrl))
        {
            var apiKey = configuration["Seq:ApiKey"];

            logger.WriteTo.Async(a => a.Seq(
                seqUrl,
                apiKey: string.IsNullOrWhiteSpace(apiKey) ? null : apiKey,
                restrictedToMinimumLevel: LogEventLevel.Verbose));
        }
    }

    private static void AddFromEnv(
        LoggerConfiguration logger,
        string property,
        string variable)
    {
        var value = Environment.GetEnvironmentVariable(variable);

        if (!string.IsNullOrWhiteSpace(value))
            logger.Enrich.WithProperty(property, value);
    }
}
