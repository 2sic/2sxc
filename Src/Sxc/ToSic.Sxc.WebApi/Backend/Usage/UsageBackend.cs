using ToSic.Eav.Apps.Sys.Permissions;
using ToSic.Eav.Apps.Views.Sys;
using ToSic.Sxc.Blocks.Sys;
using ToSic.Sxc.Blocks.Sys.Work;
using ToSic.Sys.Security.Permissions;

namespace ToSic.Sxc.Backend.Usage;

[ShowApiWhenReleased(ShowApiMode.Never)]
public class UsageBackend(
    AppWorkContextService appCtxSvc,
    AppWorkChain<WorkBlocksGetAll> appBlocksGetAll,
    AppWorkChain<WorkViewsGet> workViews,
    Generator<MultiPermissionsApp, MultiPermissionsApp.Options> appPermissions,
    IContextOfAppFactory appContextFactory)
    : ServiceBase("Bck.Usage", connect: [appCtxSvc, appPermissions, appContextFactory, workViews, appBlocksGetAll])
{
    public (ICollection<IView> Views, ICollection<BlockConfiguration> BlockConfigs) ViewUsage(int appId, Guid guid)
    {
        var l = Log.Fn<(ICollection<IView>, ICollection<BlockConfiguration>)>($"{appId}, {guid}");
        var context = appContextFactory.Create(appId);

        // extra security to only allow zone change if host user
        var permCheck = appPermissions.New(new() { SiteContext = context, App = context.AppReaderRequired });
        if (permCheck.EnsureAll(GrantSets.ReadSomething) is { Allowed: false } pcResult)
            throw new PermissionDeniedException(pcResult.ErrorMessage!);

        var appWorkCtx = appCtxSvc.ContextNew(appId);
        // treat view as a list - in case future code will want to analyze many views together
        var views = new List<IView> { workViews.New(appWorkCtx).Get(guid) };

        var blocks = appBlocksGetAll.New(appWorkCtx).AllWithView();

        return l.Return((views, blocks), $"Found {blocks.Count} content blocks");
    }
}
