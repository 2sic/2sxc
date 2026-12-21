using System.Text.Json.Serialization;
using ToSic.Eav.Apps.Inspect.Sys.Models;
using ToSic.Eav.Data.ContentTypes;
using ToSic.Eav.Data.Raw;
using ToSic.Eav.DataFormats.EavLight;
using ToSic.Eav.DataSources.Sys;
using ToSic.Eav.Ui.Edit.Sys.Dto;

namespace ToSic.Sxc.Backend.Views;

[ContentType(
    Name = "View",
    Guid = "2073aa43-4721-4f48-8356-45a7652fda85",
    Scope = "System")]
public class ViewDetailsDto : IRawEntityAutoConvert
{
    public required int Id { get; init; }

    [ContentTypeTitle]
    public required string Name { get; init; }

    [ContentTypeField(Type = ValueTypes.Object)]
    public required ViewContentTypeDto ContentType { get; init; }

    [ContentTypeField(Type = ValueTypes.Object)]
    public required ViewContentTypeDto PresentationType { get; init; }

    [ContentTypeField(Type = ValueTypes.Object)]
    public required ViewContentTypeDto ListContentType { get; init; }

    [ContentTypeField(Type = ValueTypes.Object)]
    public required ViewContentTypeDto ListPresentationType { get; init; }

    public required string TemplatePath { get; init; }
    public required bool IsHidden { get; init; }
    public required string ViewNameInUrl { get; init; }
    public required Guid Guid { get; init; }
    public required bool List { get; init; }
    public required bool HasQuery { get; init; }
    public required int Used { get; init; }

    public required bool IsShared { get; init; }

    [ContentTypeField(Type = ValueTypes.Object)]
    public required EditInfoRawPart EditInfo { get; init; }

    [ContentTypeField(Type = ValueTypes.Object)]
    public required IEnumerable<EavLightEntityReference>? Metadata { get; init; }

    [ContentTypeField(Type = ValueTypes.Object)]
    public required PermissionsInfoRawPart Permissions { get; init; }

    [JsonPropertyName("lightSpeed")]
    [ContentTypeField(Type = ValueTypes.Object)]
    public required AppMetadataDto? Lightspeed { get; init; }
}
