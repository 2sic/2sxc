using ToSic.Eav.Apps.Sys;
using ToSic.Eav.Apps.Sys.Catalog;
using ToSic.Eav.Metadata;
using ToSic.Eav.Metadata.Sys;
using ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;
using ToSic.Sys.Utils;

namespace ToSic.Sxc.Edit.Toolbar.Sys;

internal class ToolbarContextBuilder(ToolbarBuilderServices services, ILog parentLog): HelperBase(parentLog, "Tlb.Ctx")
{
    internal const int NoAppId = -1;

    internal ToolbarContext? TryBuild(object? target, string? context)
    {
        var l = Log.Fn<ToolbarContext>($"{nameof(context)}:{context}");

        // 1. Check if context had already been prepared
        if (context.ContainsInsensitive("context:"))
            return l.Return(new() { Custom = context }, "contains context:");

        // 2. Not target or context=false, return null
        if (target == null)
            return l.ReturnNull("no target");
        if (context.EqualsInsensitive(false.ToString()))
            return l.ReturnNull("context=false");


        // 3. Try to find the context from the target itself
        var appId = FindContextAppId(target);

        // 3.1 If nothing found, exit early
        if (appId is 0 or NoAppId or KnownAppsConstants.TransientAppId or < 1)
            return l.ReturnNull("no app identified");

        // 3.2 Check if the app actually exists; throws if the app doesn't exist in any zone
        var appCatalog = services.AppsCatalog.Value;
        var identity = appCatalog.AppIdentity(appId);

        // 3.3. If we're not forcing the context "true" then check cases where it's not needed
        if (!context.EqualsInsensitive(true.ToString()))
            // If we're still on the same app, and we didn't force the context, return null
            if (services.ExCtx.Value.App!.AppId == identity.AppId)
            {
                // ensure we're not in a global context where the current-context is already special
                var globalAppId = appCatalog.GetPrimaryAppOfAppId(appId, Log);
                if (globalAppId != identity.AppId)
                    return l.ReturnNull($"same app and not Global, context not forced: {identity.Show()}");
            }

        return l.Return(new() { AppId = identity.AppId, ZoneId = identity.ZoneId }, "ok");
    }

    private int FindContextAppId(object target)
    {
        var l = Log.Fn<int>();
        return target switch
        {
            // Target is entity, use it's appId
            IEntity entity => l.Return(entity.AppId, "entity-appid"),
            // Target can be entity, try to use it's AppId or fall back
            ICanBeEntity canBeEntity => l.Return(canBeEntity.Entity?.AppId ?? NoAppId, "dyn/typed entity"),
            // Target has real metadata, use it's appId (first found)
            IHasMetadata md when md.Metadata.Any() => l.Return(md.Metadata.FirstOrDefault()?.AppId ?? NoAppId, "metadata"),
            // Target has metadata internals, use that (the "todo") is a dummy for now
            IHasMetadata { Metadata: IMetadataInternals mdInternal } => l.Return(mdInternal.Context("todo")?.AppId ?? NoAppId, "metadata internal"),
            // Default / fallback
            _ => l.Return(NoAppId, "no app id")
        };
    }

}