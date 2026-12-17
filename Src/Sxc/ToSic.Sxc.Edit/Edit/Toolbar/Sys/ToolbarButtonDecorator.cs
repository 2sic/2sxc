using ToSic.Eav.Models;
using ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;
using ToSic.Sys.Utils;

namespace ToSic.Sxc.Edit.Toolbar.Sys;

/// <summary>
/// This is a decorator for Content-Types, which allows special configuration of buttons etc. on that type
/// </summary>
/// <remarks>
/// WIP new in v14; as of now only used on NoteDecorator, should have more soon
/// </remarks>
[InternalApi_DoNotUse_MayChangeWithoutNotice]
[ShowApiWhenReleased(ShowApiMode.Never)]
[ModelSpecs(ContentType = ContentTypeNameId)]
public record ToolbarButtonDecorator : ModelFromEntity
{
    public const string TypeName = "ToolbarButtonDecorator";
    public const string ContentTypeNameId = "acc185a7-f300-4468-bce8-d6a64038989d";

    public const string KeyColor = "color";
    //public const string KeyIcon = "icon";
    public const string KeyData = "data";
    public const string KeyNote = "note";

    //public const string KeyIcons = "icons";

    public string Command => GetThis("");

    public bool UiData => GetThis(false);

    public string Ui => GetThis("");

    public string UiIcon => GetThis("");

    public string UiIconAction => GetThis("");
    public string UiIconActionMode => GetThis("");

    public string UiColor=> GetThis("").Trim('#');

    internal string UiRuleParams()
    {
        var iconPrimary = UiIcon;
        var iconAction = UiIconAction;
        if (UiIconActionMode == "reverse")
            (iconPrimary, iconAction) = (iconAction, iconPrimary);

        var addOns = new
        {
            icon = iconPrimary,
            color = UiColor,
            // New v23
            icons = UiIconActionMode.HasValue()
                ? UiIconActionMode switch
                {
                    "false" => new
                    {
                        // The key "action" is important.
                        action = UiIconActionMode,
                    },
                    _ => new
                    {
                        // The key "action" is important.
                        action = iconAction,
                    }
                }
                : null,
        };

        return ToolbarBuilderUtilities.GetUi2Url()
            .SerializeWithChild(Ui, addOns) ?? "";
    }

}