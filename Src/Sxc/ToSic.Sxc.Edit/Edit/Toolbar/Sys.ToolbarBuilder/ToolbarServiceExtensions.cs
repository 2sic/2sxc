using System.Runtime.CompilerServices;
using ToSic.Sxc.Edit.Toolbar.Sys.Rules;
using ToSic.Sys.Utils;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

internal static class ToolbarBuilderExtensions
{
    /// <summary>
    /// Add one or more rules (as strings or ToolbarRule objects) according to the conventions of the [js toolbar](xref:JsCode.Toolbars.Simple)
    /// </summary>
    /// <returns>a _new_ toolbar builder - see [guide](xref:ToSic.Sxc.Services.ToolbarBuilder.Index)</returns>
    /// <remarks>
    /// History
    /// * Added in 2sxc 13
    /// </remarks>
    public static ToolbarBuilder AddInternal(this ToolbarBuilder original, ToolbarRuleBase[] newRules, [CallerMemberName] string? methodName = default)
    {
        var l = original.Log.Fn<ToolbarBuilder>(methodName);
        if (!newRules.Any())
            return l.Return(original, "no new rules");

        // Create clone with all rules
        var clone = original with
        {
            Rules = [.. original.Rules, .. newRules],
        };


        return l.Return(clone, $"clone with {newRules.Length} new rules");
    }

    internal static IToolbarBuilder AddEntityRule(
        this ToolbarBuilder original,
        string verb,
        object? target,
        ToolbarParamsCleaner.CleanedParams pars,
        string[]? propsSkip = null,
        string[]? propsKeep = null,
        string? contentType = null
    )
    {
        ToolbarTargets.TargetCheck(target);
        var command = new ToolbarRuleForEntity(
            commandName: verb,
            decoHelper: original.Services.ToolbarButtonHelper.Value,
            target: target,
            operation: pars.Operation,
            ui: pars.Ui,
            parameters: pars.Parameters,
            contentType: contentType,
            propsKeep: propsKeep,
            propsSkip: propsSkip
        );
        return original.AddInternal([command], methodName: verb);
    }

    internal static IToolbarBuilder AddListRule(
        this ToolbarBuilder original,
        string commandName,
        object? target,
        NoParamOrder npo,
        string? contentType,
        object? ui,
        object? parameters,
        string? operation,
        Func<ITweakButton, ITweakButton>? tweak,
        ITweakButton? tweakMixin = null,
        [CallerMemberName] string? methodName = default)
    {
        ToolbarTargets.TargetCheck(target);
        var pars = original.PreCleanParams(tweak, tweakMixin: tweakMixin, defOp: ToolbarRuleOps.OprAuto, operation: operation, ui: ui, parameters: parameters, methodName: methodName);
        var command = new ToolbarRuleForEntity(
            commandName: commandName,
            decoHelper: original.Services.ToolbarButtonHelper.Value,
            target: target,
            contentType: contentType,
            ui: pars.Ui,
            parameters: pars.Parameters,
            propsKeep: EntityEditInfo.KeysOfLists,
            operation: pars.Operation
        );
        return original.AddInternal([command], methodName: methodName);

    }


    internal static IToolbarBuilder AddAdminAction(
        this ToolbarBuilder original,
        string verb,
        object? ui,
        object? parameters,
        string? operation,
        object? target,
        Func<ITweakButton, ITweakButton>? tweak,
        [CallerMemberName] string? methodName = default
    )
    {
        // process tweaks, but skip early to reduce calls if null
        var tweaks = tweak == null
            ? null
            : ToolbarTweakHandler.MergeOrThrowIfCombined(tweak: tweak, ui: ui, parameters: parameters, methodName: methodName);

        var utils = original.Services.Utils;
        var paramsTweaked = tweaks == null && parameters == null
            ? null
            : utils.PrepareParams(parameters, tweaks);

        var uiTweaked = utils.PrepareUi(ui, group: original.Configuration?.Group, tweaks: tweaks?.UiMerge);
        ToolbarTargets.TargetCheck(target);
        return original.AddInternal([
                new ToolbarRuleCustom(
                    verb,
                    operation: ToolbarRuleOperation.Pick(operation, ToolbarRuleOps.OprAuto, tweaks?.ConditionValue),
                    ui: uiTweaked,
                    parameters: paramsTweaked,
                    operationCode: operation.HasValue() ? null : target as string)
            ],
            methodName: methodName);
    }

}