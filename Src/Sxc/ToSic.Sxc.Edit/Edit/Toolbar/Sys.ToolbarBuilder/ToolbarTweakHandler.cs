using System.Runtime.CompilerServices;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

/// <summary>
/// Helper to process tweaks and check if they are combined with other parameters, which is not allowed.
/// </summary>
internal class ToolbarTweakHandler
{
    /// <summary>
    /// Merges two optional tweaks and returns it.
    /// </summary>
    /// <remarks>Throws when the tweak is combined with incompatible parameters.</remarks>
    /// <param name="npo">The parameter-order marker.</param>
    /// <param name="tweak">The function that modifies the tweak button.</param>
    /// <param name="tweakMixin">The existing tweak to modify or use as the base.</param>
    /// <param name="ui">The UI configuration to validate against the tweak.</param>
    /// <param name="parameters">The parameters to validate against the tweak.</param>
    /// <param name="prefill">The prefill configuration to validate against the tweak.</param>
    /// <param name="filter">The filter configuration to validate against the tweak.</param>
    /// <param name="methodName">The name of the calling member for the exception.</param>
    /// <returns>The merged tweak button, or null when no tweak is produced.</returns>
    /// <exception cref="ArgumentException">Is thrown if tweaks are combined with other parameters, which is not supported.</exception>
    internal static ITweakButton? MergeOrThrowIfCombined(
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        ITweakButton? tweakMixin = default,
        object? ui = default,
        object? parameters = default,
        object? prefill = default,
        object? filter = default,
        [CallerMemberName] string? methodName = null)
    {
        // Run tweaks, if we have a mixin use that as the foundation
        // if we only have the mixin, use that
        var tweaks = tweak?.Invoke(tweakMixin ?? new TweakButton.TweakButton()) ?? tweakMixin;
        ErrorIfTweakCombined(tweaks, ui, parameters, prefill, filter, methodName);
        return tweaks;
    }

    /// <summary>
    /// Validate if tweak is combined with other/older parameter styles and throw if that is the case.
    /// </summary>
    /// <param name="tweak"></param>
    /// <param name="ui"></param>
    /// <param name="parameters"></param>
    /// <param name="prefill"></param>
    /// <param name="filter"></param>
    /// <param name="methodName"></param>
    /// <exception cref="ArgumentException">Is thrown if tweaks are combined with other parameters, which is not supported.</exception>
    private static void ErrorIfTweakCombined(ITweakButton? tweak, object? ui, object? parameters, object? prefill, object? filter, string? methodName)
    {
        // No tweak, nothing to check
        if (tweak == null)
            return;
        // If tweak exist, skip if nothing else was provided
        if ((parameters ?? ui ?? prefill ?? filter) == null)
            return;

        // Figure out what name to show and alternative options
        (string Name, string Alternatives) err = ui != null
            ? (nameof(ui), $".{nameof(ITweakButton.Ui)}(...), {nameof(ITweakButton.Show)}() or other methods")
            : parameters != null
                ? (nameof(parameters), $".{nameof(ITweakButton.Parameters)}(...) or other methods")
                : prefill != null
                    ? (nameof(prefill), $".{nameof(ITweakButton.Prefill)}(...)")
                    : filter != null
                        ? (nameof(filter), $".{nameof(ITweakButton.Filter)}(...)")
                        : ("unknown", "unknown problem, pls contact us");

        throw new ArgumentException(
            $"You called .{methodName}(...) using the '{nameof(tweak)}:' parameter. " +
            $"You also supplied a '{err.Name}:'. This is not allowed. When you use 'tweak', use {err.Alternatives} instead. See https://go.2sxc.org/tweak-buttons");
    }

}