using System.Runtime.CompilerServices;
using ToSic.Sxc.Edit.Toolbar.Sys.Rules;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

/// <summary>
/// Helper to process parameters passed to the toolbar, merge them etc.
/// </summary>
internal static class ToolbarParamsCleaner
{
    internal class CleanedParams
    {
        public char Operation { get; init; }
        public string? Ui { get; init; }
        public string? Parameters { get; init; }
    }

    internal class CleanedParamsWithParts: CleanedParams
    {
        /// <summary>
        /// If the tweaks have any named sub-tweaks, this will contain the pre-cleaned parameters for each of those sub-tweaks.
        /// Used in Metadata which could produce multiple buttons, each with its own tweaks.
        /// </summary>
        public Dictionary<string, CleanedParams>? Parts;
    }

    internal static CleanedParamsWithParts PreCleanParams(
        this ToolbarBuilder builder,
        Func<ITweakButton, ITweakButton>? tweak,
        ToolbarRuleOps defOp,
        NoParamOrder npo = default,
        string? operation = default,
        object? ui = default,
        object? uiMerge = default,
        string? uiMergePrefix = default,
        object? parameters = default,
        object? prefill = default,
        object? filter = default,
        string? fields = default,
        ITweakButton? tweakMixin = default, // this is usually null, but allows for more specs to be set to mix with the tweak
        [CallerMemberName] string? methodName = default)
    {
        // Process tweaks #1, but skip early to reduce calls if null
        var tweaks = tweak == null && tweakMixin == null
            ? null
            : ToolbarTweakHandler.MergeOrThrowIfCombined(tweak: tweak, tweakMixin: tweakMixin, ui: ui, parameters: parameters, prefill: prefill, filter: filter, methodName: methodName);

        var utils = builder.Services.Utils;
        // Process tweaks #2
        var paramsString = tweaks == null && parameters == null
            ? null
            : utils.PrepareParams(parameters, tweaks);

        // Combine parameters with prefill and fields
        var parsWithPrefill = utils.Prefill2Url.SerializeWithChild(paramsString, prefill, ToolbarConstants.RuleParamPrefixPrefill);
        if (fields != null)
            parsWithPrefill = utils.Filter2Url.SerializeWithChild(parsWithPrefill, new { fields });

        // Check if the tweaks have any named sub-tweaks
        // Basically this means that we have tweaks which only apply to specific targets - used in Metadata
        // So in case metadata has many buttons (for different metadata types) they could have different tweaks configuring each
        var namedParts = tweaks?.Named.Any() == true
            ? tweaks.Named
                .ToDictionary(
                    kvp => kvp.Key,
                    CleanedParams (kvp) => builder.PreCleanParams(tweak: kvp.Value, defOp: ToolbarRuleOps.OprNone)
                )
            : null;

        return new()
        {
            Operation = ToolbarRuleOperation.Pick(operation, defOp, tweaks?.ConditionValue),
            Ui = utils.PrepareUi(ui, uiMerge, uiMergePrefix, group: builder.Configuration?.Group, tweaks: tweaks?.UiMerge),
            Parameters = utils.Filter2Url.SerializeWithChild(parsWithPrefill, filter, ToolbarConstants.RuleParamPrefixFilter),
            Parts = namedParts
        };

    }
}