using System.Collections;
using ToSic.Sxc.Edit.Toolbar.Sys.Rules;
using ToSic.Sxc.Web.Sys.Html;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

/// <summary>
/// INTERNAL: Toolbar Builder implementation.
/// </summary>
/// <remarks>
/// We cannot make this internal!
/// Reason is that as soon as we run something like `Kit.Toolbar.Empty(Content)` in a razor file,
/// the result is dynamic - so the compiler evaluates the final object at runtime.
/// If the ToolbarBuilder is internal, things start to fail.
/// like AsTag() will fail, saying that RawHtmlString doesn't have that
/// So for now :( it must remain public.
///
/// Record: it's implemented as a `record` since we will clone it whenever a button is added or a rule is updated.
/// </remarks>
[ShowApiWhenReleased(ShowApiMode.Never)]
public partial record ToolbarBuilder(ToolbarBuilderServices Services)
    : HybridHtmlString, IEnumerable<string>, IToolbarBuilder
{

    #region Constructors and Init

    public ILog Log { get; } = LogFactory.Create(SxcLogName + ".TlbBld");

    #endregion

    #region Object state, init only for cloning

    internal ToolbarBuilderConfiguration Configuration { get; init; } = new();

    internal List<ToolbarRuleBase> Rules { get; init; } = [];

    #endregion



    #region ToString / ToHtmlString

    /// <summary>
    /// Also overwrite ToString() to keep functionality similar to before switch from class to record.
    /// Probably not relevant though.
    /// </summary>
    /// <returns></returns>
    public override string ToString() => ToHtmlString();

    /// <summary>
    /// Override ToHtmlString so the normal output is as expected.
    /// </summary>
    /// <returns></returns>
    protected override string ToHtmlString() => new ToolbarRenderer(this).ToHtmlString();

    #endregion



    #region AsTag AsAttribute AsJson

    public IToolbarBuilder AsTag(object? target = null) =>
        As(ToolbarHtmlModes.Standalone).With(target: target);

    public IToolbarBuilder AsAttributes(object? target = null) =>
        As(ToolbarHtmlModes.OnTag).With(target: target);

    public IToolbarBuilder AsJson(object? target = null) =>
        As(ToolbarHtmlModes.Json).With(target: target);

    /// <summary>
    /// Sets the HTML rendering mode.
    /// </summary>
    /// <param name="mode">The HTML rendering mode.</param>
    /// <returns>A toolbar builder configured with the specified HTML rendering mode.</returns>
    private ToolbarBuilder As(string mode)
        => this with { Configuration = Configuration with { HtmlMode = mode } };

    /// <summary>
    /// Helper for the AsTag, AsAttributes, AsJson methods to swap target if it was provided, otherwise just return the current instance
    /// </summary>
    private IToolbarBuilder With(object? target = default)
        => target == null ? this : Parameters(target);

    #endregion




    internal IToolbarBuilder Toolbar(
        string toolbarTemplate,
        object? target = default,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = default,
        object? parameters = default,
        object? prefill = default
    )
    {
        var updated = this.AddInternal([new ToolbarRuleToolbar(toolbarTemplate, ui: Services.Utils.PrepareUi(ui: ui, group: Configuration?.Group))]);
        // If anything is not null, then we must specify it
        return new[] { target, parameters, prefill, tweak }.Any(x => x != null)
            ? updated.Parameters(target, tweak: tweak, parameters: parameters, prefill: prefill)
            : updated;
    }


    internal T? FindRule<T>() where T : class => Rules.FirstOrDefault(r => r is T) as T;


    #region Enumerators

    [PrivateApi]
    public IEnumerator<string> GetEnumerator()
    {
        var rulesToDeliver = Rules;

        // **Special**
        // Previously standalone toolbars also hovered based on their wrapper DIV.
        // But this isn't actually useful anymore - normally hover is done with a non-standalone toolbar.
        // But we cannot change the JS defaults, because that would affect old toolbars
        // So any standalone toolbar created using the tag-builder will automatically add a settings
        // to not-hover by default. 
        // The rule must be added to the top of the list, so that any other settings will take precedence,
        // Including UI rules added to the toolbar itself
        if (Configuration.HtmlMode != ToolbarHtmlModes.Standalone)
            return rulesToDeliver.Select(r => r.ToString()).GetEnumerator();

        var standaloneSettings = new ToolbarRuleSettings(show: "always", hover: "none");
        rulesToDeliver = [standaloneSettings, .. Rules];

        return rulesToDeliver.Select(r => r.ToString()).GetEnumerator();
    }

    [PrivateApi]
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    #endregion

}
