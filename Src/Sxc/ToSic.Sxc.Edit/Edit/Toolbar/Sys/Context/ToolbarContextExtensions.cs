using ToSic.Sxc.Edit.Toolbar.Sys.Rules;
using ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

namespace ToSic.Sxc.Edit.Toolbar.Sys;

/// <summary>
/// Experimental additional context, not quite sure how it's used anymore.
/// May be obsolete.
/// </summary>
[PrivateApi("WIP 14.07.04; moved to static in v22.03")]
[ShowApiWhenReleased(ShowApiMode.Never)]
public static class ToolbarContextExtensions
{
    [PrivateApi("WIP 14.07.04; moved to static in v22.03")]
    [ShowApiWhenReleased(ShowApiMode.Never)]
    public static IToolbarBuilder Context(
        this IToolbarBuilder toolbarBuilder,
        object target
    )
    {
        // Get context, specify "true" to force it to be added
        if (toolbarBuilder is not ToolbarBuilder.ToolbarBuilder typedBuilder)
            return null!;

        var context = new ToolbarContextBuilder(typedBuilder.Services, typedBuilder.Log).TryBuild(target, true.ToString());
        var rule = new ToolbarRuleContext(decoHelper: typedBuilder.Services.ToolbarButtonHelper.Value, target: null, context: context);
        return typedBuilder.AddInternal([rule]);
    }

    /// <summary>
    /// See if toolbar itself has a context, or there are rules which have a context,
    /// or any of the rules have one
    /// </summary>
    /// <returns></returns>
    [PrivateApi("WIP / Debugging")]
    [ShowApiWhenReleased(ShowApiMode.Never)]
    internal static ToolbarContext? GetContext2(this ToolbarBuilder.ToolbarBuilder tlb)
        => tlb.Rules.OfType<ToolbarRuleContext>().FirstOrDefault()?.Context
           ?? tlb.Rules.FirstOrDefault(r => r.Context != null)?.Context;

}