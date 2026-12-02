using System.Collections;
using ToSic.Sxc.Web.Sys.Url;
using ToSic.Sys.Utils;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

[ShowApiWhenReleased(ShowApiMode.Never)]
internal class FilterValueProcessor : IUrlParameterInGroupOperation
{

    public UrlParameter? Process(UrlParameter? set)
    {
        // Basic cases where we don't change anything
        if (set?.Value == null || set.Value is string || set.Value.IsNumeric())
            return set;

        // If the value is an entity / dynamic-entity, return it as an id
        if (set.Value is ICanBeEntity entity)
            return set with { Value = entity.Entity.EntityId };

        // Check array / list of items to filter for
        // Make sure that if they have IDs or Entity-like objects they will be reduced to their ID
        if (set.Value is not IEnumerable enumerable)
            return set; // Fallback

        var ids = enumerable
            .Cast<object>()
            .Select(o => o switch
            {
                string str => str,
                ICanBeEntity oEnt => oEnt.Entity.EntityId.ToString(),
                not null when o.IsNumeric() => o.ToString(),
                _ => null
            })
            .OfType<string>()
            .ToArray();
        return set with { Value = ids };
    }
}