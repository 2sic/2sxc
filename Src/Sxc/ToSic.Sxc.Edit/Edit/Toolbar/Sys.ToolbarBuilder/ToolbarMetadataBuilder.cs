using ToSic.Eav.Metadata;
using ToSic.Sxc.Edit.Toolbar.Sys.Rules;
using ToSic.Sys.Utils;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

/// <summary>
/// Service to help build metadata buttons; quite complex.
/// </summary>
/// <param name="log"></param>
internal class ToolbarMetadataBuilder(ILog log)
{
    internal ToolbarRuleBase[] GenerateRules(
        ToolbarBuilder builder,
        object target,
        string? contentTypes,
        string? context,
        ToolbarBuilderParams.CleanedParamsWithParts pars)
    {
        var finalTypes = GetMetadataTypeNames(target, contentTypes);
        var realContext = new ToolbarContextBuilder(builder.Services, log).TryBuild(target, context);

        var mdsToAdd = finalTypes
            .Select(ToolbarRuleBase (type) =>
            {
                var partsForThis = pars.Parts?.TryGetValue(type, out var p) == true
                    ? p
                    : pars;

                return new ToolbarRuleMetadata(
                    target: target,
                    typeName: type,
                    operation: partsForThis.Operation,
                    decoHelper: builder.Services.ToolbarButtonHelper.Value,
                    ui: partsForThis.Ui,
                    parameters: partsForThis.Parameters,
                    context: realContext
                );
            })
            .ToArray();

        return mdsToAdd;
    }

    private ICollection<string> GetMetadataTypeNames(object? target, string? contentTypes)
    {
        var types = contentTypes.CsvToArrayWithoutEmpty();
        if (!types.Any())
            return FindMetadataRecommendations(target);

        var typesToReturn = types
            .SelectMany(t => t == "*" ? FindMetadataRecommendations(target) : [t])
            .ToList();

        return typesToReturn;
    }

    private string[] FindMetadataRecommendations(object? target)
    {
        var l = log.Fn<string[]>();
        // ReSharper disable once ConvertIfStatementToSwitchStatement
        if (target == null)
            return l.Return([], "null");

        if (target is IHasMetadata withMetadata)
            target = withMetadata.Metadata;

        if (target is not IMetadata mdOf)
            return l.Return([], "not metadata");

        var recommendations = mdOf.Target?.Recommendations ?? [];

        return l.Return(recommendations, "ok");
    }

}