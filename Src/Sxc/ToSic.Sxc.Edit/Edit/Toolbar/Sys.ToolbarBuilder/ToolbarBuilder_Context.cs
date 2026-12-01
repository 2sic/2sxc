using ToSic.Sxc.Edit.Toolbar.Sys.Rules;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

partial record ToolbarBuilder : IToolbarBuilderContext
{
    private const int NoAppId = -1;

    public IToolbarBuilder Context(
        object target
    )
    {
        // Get context, specify "true" to force it to be added
        var context = new ToolbarContextBuilder(Services, Log).TryBuild(target, true.ToString());
        var rule = new ToolbarRuleContext(decoHelper: Services.ToolbarButtonHelper.Value, target: null, context: context);
        return this.AddInternal([rule]);
    }

    /// <summary>
    /// See if toolbar itself has a context, or there are rules which have a context,
    /// or any of the rules have one
    /// </summary>
    /// <returns></returns>
    ToolbarContext? IToolbarBuilderContext.GetContext()
        => Rules.OfType<ToolbarRuleContext>().FirstOrDefault()?.Context
           ?? Rules.FirstOrDefault(r => r.Context != null)?.Context;
    
}