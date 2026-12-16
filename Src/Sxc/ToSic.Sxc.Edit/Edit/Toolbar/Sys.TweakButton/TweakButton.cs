using System.Collections;
using System.Collections.Immutable;
using System.Text.Json;
using ToSic.Eav.Serialization.Sys.Json;
using ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;
using ToSic.Sxc.Web.Sys.Url;
using ToSic.Sys.Utils;

namespace ToSic.Sxc.Edit.Toolbar.Sys.TweakButton;

/// <summary>
/// Must be public because of side effect with old/dynamic razor.
/// Example which would fail if it's internal:
/// - `tweak: b => b.Tooltip(Resources.LabelRegistrations).Filter("EventDate", d.EntityId))`
/// In this case `.Filter` would fail because the tooltip comes from a dynamic object,
/// so then the compiler will eval the resulting object, and it can't be internal.
/// </summary>
[ShowApiWhenReleased(ShowApiMode.Never)]
internal class TweakButton: ITweakButton
{
    public IImmutableList<object?> UiMerge { get; }

    public IImmutableList<object?> ParamsMerge { get; }

    public IImmutableDictionary<string, Func<ITweakButton, ITweakButton>> Named { get; }

    public bool? ConditionValue { get; }

    /// <summary>
    /// Constructor for new tweak.
    /// </summary>
    internal TweakButton()
    {
        UiMerge = EmptyUiOrParams;
        ParamsMerge = EmptyUiOrParams;
        Named = EmptyNamed;
    }

    /// <summary>
    /// Clone constructor, requires an original.
    /// </summary>
    private TweakButton(ITweakButton original,
        IImmutableList<object?>? ui = default,
        IImmutableList<object?>? parameters = default,
        IImmutableDictionary<string, Func<ITweakButton, ITweakButton>>? named = default,
        bool? condition = null)
    {
        UiMerge = ui ?? original.UiMerge;
        ParamsMerge = parameters ?? original.ParamsMerge;
        Named = named ?? original.Named;
        ConditionValue = condition ?? original.ConditionValue;
    }

    private static readonly IImmutableList<object?> EmptyUiOrParams = ImmutableList.Create<object?>();
    private static readonly IImmutableDictionary<string, Func<ITweakButton, ITweakButton>> EmptyNamed
        = ImmutableDictionary<string, Func<ITweakButton, ITweakButton>>.Empty;

    ///// <summary>
    ///// Helper to create an empty TweakButton function as fallback when not provided.
    ///// </summary>
    ///// <param name="btn"></param>
    ///// <returns></returns>
    //internal static ITweakButton NoOp(ITweakButton btn) => btn;

    #region UI

    public ITweakButton Note(
        string? note,
        NoParamOrder npo = default,
        string? type = default,
        string? background = default,
        int delay = default,
        int linger = default,
        string? format = default
    )
    {
        var noteProps = new Dictionary<string, object?> { [nameof(note)] = note };
        if (type != default)
            noteProps[nameof(type)] = type;
        if (background != default)
            noteProps[nameof(background)] = background;
        if (delay != default)
            noteProps[nameof(delay)] = delay;
        if (linger != default)
            noteProps[nameof(linger)] = linger;
        if (format != default)
            noteProps[ToolbarConstants.NoteSettingHtml] = format.EqualsInsensitive(ToolbarConstants.NoteFormatHtml);
        return Ui(new { note = noteProps });
    }

    public ITweakButton Show(bool show = true)
        => Ui(ToolbarConstants.RuleShow, show ? "true" : "false");

    public ITweakButton Color(string? color = default, NoParamOrder npo = default, string? background = default,
        string? foreground = default)
    {
        if (color == default)
        {
            color = background;
            if (foreground != default) color += $",{foreground}";
        }

        // Remove hashes, because they break the URL api, and spaces, as they shouldn't be there
        color = color?.Replace("#", "").Replace(" ", "");

        return Ui(ToolbarConstants.RuleColor, color);
    }

    public ITweakButton Tooltip(string value)
        => value.IsEmptyOrWs() ? this : Ui(ToolbarConstants.RuleTooltip, value);

    public ITweakButton Group(string value)
        => value.IsEmptyOrWs() ? this : Ui(ToolbarConstants.RuleGroup, value);

    //public ITweakButton Icon(string value)
    //    => Icon(value, npo: default, name: default);

    public ITweakButton Icon(
        string? value = default,
        NoParamOrder npo = default,
        string? name = default,
        bool? show = default)
    {
        // If show is false (not null/true) then prioritize this...but only if we have a name,
        // otherwise we don't know what to hide, so then we just ignore it and continue with the normal logic
        if (show is false)
            return name.IsEmptyOrWs()
                ? this
                // if it's false, hide the icon, but only if a name was provided, otherwise it's just ignored
                : Ui(new ObjectToUrl().SerializeChild($"{name}=false", prefix: "icons:"));

        return value.IsEmptyOrWs()
                ? this
                : name.IsEmptyOrWs()
                    ? Ui(new { icon = value })
                    // 2dm 2026-12-17 The following is a bit hacky, it uses the pattern
                    // we already use for parameters.
                    // It's not really nice, it would be better to pass in a dictionary,
                    // But the internal conversion system does not properly merge these objects if we apply it multiple times
                    // in which case only the last addition would be preserved
                    // So for now it's ugly, but the JS picks it up just like parameters and gets it to work
                    //: Ui(new { icons = new Dictionary<string, string> { { name, value } } });
                    : Ui(new ObjectToUrl().SerializeChild(
                        $"{name}={UiValueProcessor.Json64Prefix}{JsonSerializer.Serialize(value, JsonOptions.SafeJsonForHtmlAttributes).Utf8ToBase64()}",
                        prefix: "icons:"));
    }


    public ITweakButton Classes(string value)
        => value.IsEmptyOrWs() ? this : Ui(ToolbarConstants.RuleClass, value);

    public ITweakButton Position(int value)
        => Ui(ToolbarConstants.RulePosition, value);

    public ITweakButton Ui(object? value)
        => value == null ? this : new(this, UiMerge.Add(value));

    public ITweakButton Ui(string name, object? value)
        => (value ?? name) == null ? this : Ui($"{name}={value}");

    #endregion

    #region Params

    /// <summary>
    /// Do null-check, then convert any possible object to url using an additional prefix
    /// </summary>
    /// <param name="value"></param>
    /// <param name="prefix"></param>
    /// <returns></returns>
    private ITweakButton ParamObjInternal(object? value, string? prefix)
        => value == null
            ? this
            : ParamAddProcessed(new ObjectToUrl().SerializeChild(value, prefix));

    private ITweakButton ParamObjInternal(string name, object? value, string? prefix)
        // todo: check if we can properly serialize the value...object
        => (value ?? name) == null
            ? this
            : ParamAddProcessed(new ObjectToUrl().SerializeChild($"{name}={ValueToString(value)}", prefix));

    private ITweakButton ParamAddProcessed(object? value)
        => new TweakButton(this, parameters: ParamsMerge.Add(value));

    public ITweakButton Filter(object value)
        => ParamObjInternal(value, ToolbarConstants.RuleParamPrefixFilter);

    public ITweakButton Filter(string name, object value)
        => ParamObjInternal(name, value, ToolbarConstants.RuleParamPrefixFilter);

    public ITweakButton FormParameters(object value)
        => ParamObjInternal(value, ToolbarConstants.RuleParamPrefixForm);
    
    public ITweakButton FormParameters(string name, object value)
        => ParamObjInternal(name, value, ToolbarConstants.RuleParamPrefixForm);

    public ITweakButton Parameters(object? value)
        => value == null ? this : ParamAddProcessed(value);

    public ITweakButton Parameters(string name, object? value)
        => ParamObjInternal(name, value, null /* no special prefix */);

    public ITweakButton Prefill(object value)
        => ParamObjInternal(value, ToolbarConstants.RuleParamPrefixPrefill);

    public ITweakButton Prefill(string name, object value)
        => ParamObjInternal(name, value, ToolbarConstants.RuleParamPrefixPrefill);

    public ITweakButton UiFields(string value)
        => ParamObjInternal(ToolbarConstants.RuleParamUiFields, value, null /* no special prefix */);

    public ITweakButton XCustom(string prefix, string name, object value)
        => ParamObjInternal(name, value, prefix + (prefix.EndsWith(":") ? "" : ":"));

    /// <summary>
    /// WIP trying to get Filter with an array of IDs to return [1,2,3] instead of Int32[]
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    private static string? ValueToString(object? value)
        => value switch
        {
            null => null,
            string str => str,
            bool bln => bln ? "true" : "false",
            IEnumerable => JsonSerializer.Serialize(value),
            _ => value.ToString()
        };

    /// <summary>
    /// Special internal add-rule, which is typically on the main toolbar,
    /// but will then only be applied to buttons with exactly this name...?
    ///
    /// Used in image responsive to add notes to the buttons,
    /// but different notes for e.g. Copyright etc.
    ///
    /// Not fully documented or standardized.
    /// </summary>
    /// <param name="name"></param>
    /// <param name="tweak"></param>
    /// <returns></returns>
    public ITweakButton AddNamed(string name, Func<ITweakButton, ITweakButton>? tweak)
        => tweak == null ? this : new(this, named: Named.Add(name, tweak));

    #endregion

    public ITweakButton Condition(bool value)
        => new TweakButton(this, condition: value);

}