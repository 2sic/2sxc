using System.Text.Json;
using ToSic.Eav.Serialization.Sys.Json;
using ToSic.Sxc.Services;
using ToSic.Sxc.Sys.Render.PageFeatures;
using Attribute = ToSic.Razor.Markup.Attribute;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

internal class ToolbarRenderer(ToolbarBuilder builder)
{
    private const string ErrRenderMessage = "error: can't render toolbar to html, missing context";

    public string ToHtmlString()
    {
        // Get edit, but don't exit if null, as the Render (later on) will add comments if Edit is null
        var editSvc = builder.Services.ExCtx.Value.GetService<IEditService>(reuse: true);

        // As the config can change before render, put `this` into a variable first
        var finalToolbar = builder;
        var (enabled, showNonAdmin) = CheckShowConditions(editSvc);

        // If we show to everyone, then we must make sure that the toolbars API is loaded in JS
        // since in this case it may not be activated
        if (showNonAdmin)
        {
            builder.Services.ExCtx.Value.GetService<IPageService>(reuse: true)
                .Activate(SxcPageFeatures.ToolbarsInternal.NameId);

            finalToolbar = builder with { Configuration = builder.Configuration with { ShowForce = true } };
        }

        // Show toolbar or a Demo-Informative-Toolbar
        var demoChecker = new ToolbarDemoHelper(builder);
        if (demoChecker.ShouldSwitchToItemDemoMode())
            finalToolbar = demoChecker.CreateStandaloneItemDemoToolbar();       // Implement Demo-Mode with info-button only

        // don't show toolbar if not enabled (or not for everyone)
        return enabled
            ? Render(finalToolbar, editSvc)
            : "";
    }


    private (bool enabled, bool showNonAdmin) CheckShowConditions(IEditService? editSvc)
    {
        // Get initial enabled from the Edit Service
        var enabled = editSvc?.Enabled == true;

        // Check force show for Everyone, because
        // 1. the configuration says so
        // 2. because the page-level Edit object says we're in demo mode
        var showNonAdmins = builder.Configuration.ShowForEveryone == true;
        enabled = enabled || showNonAdmins;

        // Check if enabled for certain groups
        var user = builder.Services.ExCtx.Value.CmsContext.User;
        var overrideShow = new ToolbarConfigurationShowHelper()
            .OverrideShowBecauseOfRoles(builder.Configuration, user);
        enabled = overrideShow ?? enabled;
        showNonAdmins = overrideShow ?? showNonAdmins;

        // If enabled, then still check if conditions would deny again
        // Check if conditions don't allow - in which case we return nothing.
        // Only test conditions if the toolbar would show - otherwise ignore
        if (!enabled)
            return (enabled, showNonAdmins);

        if (builder.Configuration.Condition == false || builder.Configuration.ConditionFunc?.Invoke() == false)
            return (false, false);

        return (enabled, showNonAdmins);
    }


    private string Render(ToolbarBuilder builder, IEditService? edit)
    {
        var mode = builder.Configuration.HtmlMode?.ToLowerInvariant()
                   ?? ToolbarHtmlModes.OnTag;
        switch (mode)
        {
            case ToolbarHtmlModes.OnTag:
                return edit == null
                    ? new Attribute(ToolbarConstants.ToolbarAttributeName, ErrRenderMessage).ToString() // add error
                    : new ItemToolbarV14(builder).Render(true).ToString();
            case ToolbarHtmlModes.Standalone:
                return edit == null
                    ? $"<!-- {ErrRenderMessage} -->" // add error
                    : new ItemToolbarV14(builder).Render(false).ToString();
            case ToolbarHtmlModes.Json:
                var rules = builder.Rules
                    .Select(r => r.ToString())
                    .Where(r => r != "")
                    .ToArray();
                return JsonSerializer.Serialize(rules, JsonOptions.SafeJsonForHtmlAttributes);
            default:
                return $"error: toolbar ToString mode '{mode}' is not known";
        }

    }
}