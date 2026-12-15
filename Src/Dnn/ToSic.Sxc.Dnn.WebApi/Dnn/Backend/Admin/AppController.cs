using System.Web;
using ToSic.Eav.Apps.ImportExport.Sys;
using ToSic.Eav.ImportExport.Sys;
using ToSic.Eav.WebApi.Admin.Sys;
using ToSic.Eav.WebApi.Sys;
using ToSic.Eav.WebApi.Sys.ImportExport;
using ToSic.Sxc.Dnn.WebApi.Sys;
using ToSic.Sxc.Dnn.WebApi.Sys.HttpJson;
using RealController = ToSic.Eav.WebApi.Admin.Sys.AppControllerReal;

namespace ToSic.Sxc.Dnn.Backend.Admin;

// [DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Admin)] can't be used, because it forces the security
// token, which fails in the cases where the url is called using get, which should result in a download
// [ValidateAntiForgeryToken] because the exports are called by the browser directly (new tab) 
// we can't set this globally (only needed for imports)
[DnnLogWebApi, DnnLogExceptions, ConfigureJsonOnlyResponse] // #CompositionOverInheritance
[ShowApiWhenReleased(ShowApiMode.Never)]
public class AppController : DnnApiController, IAppController
{
    #region WebApi Composition Infrastructure

    public ILog Log => field ??= LogFactory.Create("Api." + RealController.LogSuffix);

    private DnnWebApiHelper SysHlp => field ??= new(this, EavWebApiConstants.HistoryNameWebApi);

    #endregion


    private RealController Real => SysHlp.GetServiceNoExCtx<RealController>();

    /// <inheritdoc />
    [HttpDelete]
    [ValidateAntiForgeryToken]
    [SupportedModules(DnnSupportedModuleNames)]
    [DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Admin)]
    public void App(int zoneId, int appId, bool fullDelete = true)
    {
        this.PreventServerTimeout600();
        Real.App(zoneId, appId, fullDelete);
    }

    /// <inheritdoc />
    [HttpPost]
    [ValidateAntiForgeryToken]
    [SupportedModules(DnnSupportedModuleNames)]
    [DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Admin)]
    public void App(int zoneId, string name, int? inheritAppId = null) => Real.App(zoneId, name, inheritAppId);


    /// <inheritdoc />
    [HttpGet]
    [ValidateAntiForgeryToken]
    [DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Admin)]
    public bool FlushCache(int zoneId, int appId) => Real.FlushCache(zoneId, appId);

    /// <inheritdoc />
    [HttpGet]
    public HttpResponseMessage Export(int zoneId, int appId, bool includeContentGroups, bool resetAppGuid, bool assetsAdam, bool assetsSite, bool assetAdamDeleted = true)
        => Real.Export(new(zoneId, appId, includeContentGroups, resetAppGuid, assetsAdam, assetsSite, assetAdamDeleted))
            .ToHttpResponse(this);

    /// <inheritdoc />
    [HttpGet]
    [ValidateAntiForgeryToken]
    [SupportedModules(DnnSupportedModuleNames)]
    [DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Admin)]
    public PathCasePreflightResult PathCasePreflight(int zoneId, int appId)
        => Real.PathCasePreflight(zoneId, appId);


    /// <inheritdoc />
    [HttpGet]
    [ValidateAntiForgeryToken]
    public async Task<bool> SaveData(int zoneId, int appId, bool includeContentGroups, bool resetAppGuid, bool withPortalFiles = false)
        => (await Real.SaveData(new(zoneId, appId, includeContentGroups, resetAppGuid, WithSiteFiles: withPortalFiles))).Data;

    /// <inheritdoc />
    [HttpPost]
    [ValidateAntiForgeryToken]
    [DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Host)]
    public Task<ImportResult> Reset(int zoneId, int appId, bool withPortalFiles = false)
    {
        this.PreventServerTimeout600();
        return Real.Reset(zoneId, appId, PortalSettings.DefaultLanguage, withPortalFiles);
    }

    /// <inheritdoc />
    [HttpPost]
    [ValidateAntiForgeryToken]
    [DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Admin)]
    public ImportResult Import(int zoneId)
    {
        this.PreventServerTimeout600();
        return Real.Import(new(Request, HttpContext.Current.Request), zoneId, HttpContext.Current.Request["Name"]);
    }


    /// <inheritdoc />
    [HttpPost]
    [ValidateAntiForgeryToken]
    [DnnModuleAuthorize(AccessLevel = SecurityAccessLevel.Admin)]
    public ImportResult InstallPendingApps(int zoneId, IEnumerable<PendingAppRaw> pendingApps)
    {
        this.PreventServerTimeout600();
        return Real.InstallPendingApps(zoneId, pendingApps);
    }
}
