using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Oqtane.Infrastructure;
using ToSic.Eav;
using ToSic.Eav.Run.Startup;
using ToSic.Eav.Sys;
using ToSic.Razor.StartUp;
using ToSic.Sxc.Backend;
using ToSic.Sxc.Code.Sys.HotBuild;
using ToSic.Sxc.DataSources;
using ToSic.Sxc.Oqt.Server.Adam.Imageflow;
using ToSic.Sxc.Oqt.Server.Controllers;
using ToSic.Sxc.Oqt.Server.Controllers.AppApi;
using ToSic.Sxc.Oqt.Shared;
using ToSic.Sxc.Run.Startup;
using ToSic.Sys.Boot;
using ToSic.Sys.Configuration;
using ToSic.Sys.Security.Encryption;
using static ToSic.Sxc.Oqt.Server.WebApi.OqtWebApiConstants;

namespace ToSic.Sxc.Oqt.Server.StartUp;

[ShowApiWhenReleased(ShowApiMode.Never)]
public class OqtStartup : IServerStartup
{
    internal IConfigurationRoot Configuration { get; }

    public OqtStartup()
    {
        // Configuration is used to provide Master tenant sql connection string to 2sxc eav.
        var builder = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        Configuration = builder.Build();
    }

    public void ConfigureServices(IServiceCollection services)
    {
        // Select the complete logging stack once at startup: true enables MEL; missing, invalid or false uses Legacy.
        // Changing this setting requires an application restart.
        var useMel = bool.TryParse(Configuration["Logging:2sxc:UseMel"], out var enabled) && enabled;
        // DI must reuse the pre-DI factory so all logs stay in the selected stack.
        services.TryAddSingleton<ILogFactory>(LogFactory.Initialize(useMel));

        // 1. Enable dynamic razor compiling
        services.AddRazorPages()
            .AddRazorRuntimeCompilation(options =>
            {
                var dllLocation = typeof(Oqtane.Server.Program).Assembly.Location;
                var dllPath = Path.GetDirectoryName(dllLocation);
                foreach (var dllFile in Directory.GetFiles(dllPath, "*.dll"))
                    options.AdditionalReferencePaths.Add(dllFile);

                CaseInsensitiveSxcFileProvider.Wrap(options.FileProviders);
            });

        // TODO: STV - MAKE SURE OUR CONTROLLERS RULES ONLY APPLY TO OURS, NOT TO override rules on normal Oqtane controllers

        // 2. Register EAV & 2sxc
        services
            .AddSxcOqtane()                 // Always first add your override services
            .AddOqtSxcDataSources()
            .AddSxcRazor()                  // this is the .net core Razor compiler
            .AddAdamWebApi<int, int>()      // This is used to enable ADAM WebAPIs
            .AddSxcWebApi()                 // This adds all the standard backend services for WebAPIs to work
            .AddSxcWorkDataSourceProviders()
            .AddSxcCustom()                 // Anything around custom code
            .AddSxcCode()
            .AddSxcCodeHotBuild()
            .AddSxcEngines()
            .AddSxcImages()
            // Core 2sxc services
            .AddSxcApps()
            .AddSxcEdit()
            .AddSxcData()
            .AddSxcAdam()
            .AddSxcAdamWork<int, int>()
            .AddSxcBlocks()
            .AddSxcRender()
            .AddSxcCms()
            .AddSxcServices()
            .AddSxcServicesObsolete()
            .AddSxcWeb()
            .AddSxcLightSpeed()             // LightSpeed services
            .AddSxcCodeGen()                // Code generation services
            .AddSxcCore()

            .AddSxcCodeFallbacks()
            .AddSxcAppsFallbacks()
            .AddSxcCoreFallbacks()

            .AddEavAll(useMel)              // Core EAV services, including the selected logging stack
            .AddEavAllFallbacks()
            .AddEavWebApiTypedAfterEav()
            .AddOqtAppWebApi()              // Oqtane App WebAPI stuff
            .AddRazorBlade();               // RazorBlade helpers for Razor in the edition used by Oqtane

        // 2sxc Oqtane blob services for Imageflow and other customizations.
        services.AddImageflowExtensions();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        var serviceProvider = app.ApplicationServices.GetRequiredService<ISysServiceProvider>();
        LogFactory.Bind(serviceProvider);

        var globalConfig = serviceProvider.Build<IGlobalConfiguration>();
        globalConfig.ConnectionString(Configuration.GetConnectionString("DefaultConnection"));
        globalConfig.GlobalFolder(Path.Combine(env.ContentRootPath, "wwwroot", "Modules", OqtConstants.PackageName));
        globalConfig.AppDataTemplateFolder(Path.Combine(env.ContentRootPath, "Content", "2sxc", "system", FolderConstants.DataFolderProtected, FolderConstants.NewAppFolder));
        globalConfig.DataFolder(Path.Combine(env.ContentRootPath, "Content", "2sxc", "system", FolderConstants.DataFolderProtected, FolderConstants.DataSubFolderSystem));
        globalConfig.TemporaryFolder(Path.Combine(env.ContentRootPath, "Content", "2sxc", "system", FolderConstants.TemporaryFolder));
        globalConfig.InstructionsFolder(Path.Combine(env.ContentRootPath, "Content", "2sxc", "system", FolderConstants.InstructionsFolder));
        globalConfig.AssetsVirtualUrl($"~/Modules/{OqtConstants.PackageName}/assets/");
        globalConfig.SharedAppsFolder($"/{OqtConstants.AppRoot}/{OqtConstants.TenantsFolderName}/1/{OqtConstants.SitesFolderName}/{OqtConstants.SharedAppFolder}/"); // "/2sxc/Tenants/1/Sites/Shared"
        globalConfig.TempAssemblyFolder(Path.Combine(env.ContentRootPath, FolderConstants.DataFolderProtected, FolderConstants.TempAssemblyFolder)); // ".../App_Data/2sxc.bin"
        globalConfig.CshtmlAssemblyFolder(Path.Combine(env.ContentRootPath, FolderConstants.DataFolderProtected, FolderConstants.CshtmlAssemblyFolder)); // ".../App_Data/2sxc.bin.cshtml"
        globalConfig.CryptoFolder(Path.Combine(env.ContentRootPath, FolderConstants.DataFolderProtected, FolderConstants.CryptoFolder)); // ".../App_Data/2sxc.crypto"

        // ensure we have an instance
        var assemblyResolver = serviceProvider.Build<AssemblyResolver>();

        // Load features from configuration
        // NOTE: On first installation of 2sxc module in oqtane, this code can not load all 2sxc global types
        // because it has dependency on ToSic_Eav_* sql tables, before this tables are actually created by oqtane 2.3.x,
        // but after next restart of oqtane application all is ok, and all 2sxc global types are loaded as expected

        RunBootProcesses(serviceProvider);

        // Clean the App_Data/2sxc.bin folder
        serviceProvider.Build<Util>().CleanTempAssemblyFolder();

        // Configure Sxc endpoints and dialogs
        app.UseEndpoints(endpoints =>
        {
            // Sxc API Endpoints
            // Mapped directly; these will be matched based on their patterns.
            foreach (var pattern in SxcEndpointPatterns)
                endpoints.Map(pattern, AppApiMiddleware.InvokeAsync);

            // Sxc Dialogs
            // Mapped as fallbacks for specific URL patterns.
            foreach (var (url, page, setting) in SxcDialogs)
                endpoints.MapFallback(url, context => EditUiMiddleware.PageOutputCached(context, env, page, setting));
        });
    }

    internal static void RunBootProcesses(ISysServiceProvider serviceProvider)
    {
        // Boot processes such as the preset app loader depend on scoped services.
        using var scope = serviceProvider.CreateScope();
        scope.GetSysServiceProvider().Build<BootCoordinator>().StartUp();
    }

    public void ConfigureMvc(IMvcBuilder mvcBuilder)
    {
        // Do nothing
    }
}
