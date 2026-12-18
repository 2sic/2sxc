using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Oqtane.Infrastructure;

namespace ToSic.Sxc.Oqtane.Aspire;

/// <summary>Optional local demo plugin, discovered by Oqtane in the server output folder.</summary>
public sealed class AspireStartup : IServerStartup
{
    public void ConfigureServices(IServiceCollection services)
    {
        // Read the same output file as OqtStartup, including when running under IIS Express.
        using var config = new ConfigurationManager();
        config.AddJsonFile("appsettings.json");
        if (!bool.TryParse(config["Logging:2sxc:UseMel"], out var enabled) || !enabled)
            return;

        services.AddOpenTelemetry()
            .ConfigureResource(resource => resource.AddService("2sxc-oqtane", autoGenerateServiceInstanceId: false))
            .WithTracing(tracing => tracing.AddSource("Microsoft.AspNetCore")
                .AddOtlpExporter(exporter => ConfigureExporter(exporter, "traces")));

        services.AddLogging(logging =>
        {
            logging.AddFilter<OpenTelemetryLoggerProvider>(null, LogLevel.None);
            logging.AddFilter<OpenTelemetryLoggerProvider>("ToSic.", LogLevel.Trace);
            logging.AddOpenTelemetry(options =>
            {
                options.IncludeFormattedMessage = true;
                options.AddOtlpExporter(exporter => ConfigureExporter(exporter, "logs"));
            });
        });
    }

    private static void ConfigureExporter(OtlpExporterOptions exporter, string signal)
    {
        exporter.Protocol = OtlpExportProtocol.HttpProtobuf;
        exporter.Endpoint = new($"http://127.0.0.1:4318/v1/{signal}");
        exporter.HttpClientFactory = () => new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false,
            UseProxy = false
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env) { }

    public void ConfigureMvc(IMvcBuilder mvcBuilder) { }
}
