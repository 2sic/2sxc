using ToSic.Eav.Apps.Assets;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

/// <summary>
/// Helpers to validate / check the targets.
/// </summary>
internal class ToolbarTargets
{
    internal static void TargetCheck(object? target)
    {
        if (target is IAsset)
            throw new("Got a 'target' parameter which seems to be an adam-file. " +
                      "This is not allowed. " +
                      "Were you trying to target the .Metadata of this file? if so, add .Metadata to the target object.");
    }

    /// <summary>
    /// Helper to correct scenarios where the target is actually parameters.
    /// </summary>
    /// <param name="target"></param>
    /// <param name="parameters"></param>
    /// <returns></returns>
    internal static (object? target, object? parameters) FixTargetIsParameters(object? target, object? parameters)
    {
        // No target, or parameters supplied
        if (parameters != null || target == null)
            return (target, parameters);

        // Basically only keep the target as is, if it's a known target
        if (target is IEntity or ICanBeEntity or IEnumerable<IEntity> or IEnumerable<ICanBeEntity>)
            return (target, null);

        return (null, target);
    }
}