using ToSic.Sxc.Edit.Toolbar.Sys.Rules;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

partial record ToolbarBuilder
{
    public IToolbarBuilder Settings(
        NoParamOrder npo = default,
        string? show = default,
        string? hover = default,
        string? follow = default,
        string? classes = default,
        string? autoAddMore = default,
        object? ui = default,
        object? parameters = default)
        => this.AddInternal([
            new ToolbarRuleSettings(show: show, hover: hover, follow: follow, classes: classes,
                autoAddMore: autoAddMore,
                ui: Services.Utils.PrepareUi(ui: ui, group: Configuration?.Group), parameters: Services.Utils.Par2Url.Serialize(parameters))
        ]);


    public IToolbarBuilder Parameters(
        object? target = default,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = default,
        object? parameters = default,
        object? prefill = default,
        string? context = default
    )
    {
        ToolbarTargets.TargetCheck(target);
        var clone = new ToolbarBuilder(this) { Rules = [.. Rules] }; // initialize Rules with spread operator syntax because it is reference type

        // see if we already have a params rule, if yes remove to then later clone and add again
        var previous = clone.FindRule<ToolbarRuleForParams>();
        if (previous != null)
            clone.Rules.Remove(previous);

        // detect if the first parameter (target) is a parameters object
        (target, parameters) = ToolbarTargets.FixTargetIsParameters(target, parameters);

        // Use new or previous target
        target ??= previous?.Target;

        // Must create a new one, to not change the original which is still in the original object
        var utils = Services.Utils;
        var uiWithPrevious = utils.PrepareUi(ui: previous?.Ui, uiMerge: ui, group: Configuration?.Group);
        var partsWithPrevious = utils.Par2Url.SerializeWithChild(previous?.Parameters, parameters);
        var parts = this.PreCleanParams(tweak, defOp: ToolbarRuleOps.OprNone, ui: uiWithPrevious, parameters: partsWithPrevious, prefill: prefill);

        //var parsWithPrefill = Utils.Prefill2Url.SerializeWithChild(partsWithPrevious, prefill, PrefixPrefill);

        var newParamsRule = new ToolbarRuleForParams(
            target: target,
            ui: parts.Ui,
            parameters: parts.Parameters,
            context: new ToolbarContextBuilder(Services, Log).TryBuild(target, context) ?? previous?.Context,
            decoHelper: Services.ToolbarButtonHelper.Value
        );

        clone.Rules.Add(newParamsRule);

        return clone;
    }


}