using System.Configuration;
using DotNetNuke.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ToSic.Sxc.Dnn.Aspire;

/// <summary>Optional local demo plugin, discovered by DNN in the website bin folder.</summary>
public sealed class AspireStartup : IDnnStartup
{
    public void ConfigureServices(IServiceCollection services)
    {
        if (!bool.TryParse(ConfigurationManager.AppSettings["Logging:2sxc:UseMel"], out var enabled) || !enabled)
            return;

        services.AddLogging(logging =>
        {
            logging.AddFilter<AspireLoggerProvider>(null, LogLevel.None);
            logging.AddFilter<AspireLoggerProvider>("ToSic.", LogLevel.Trace);
            logging.Services.AddSingleton<ILoggerProvider, AspireLoggerProvider>();
        });
    }
}
