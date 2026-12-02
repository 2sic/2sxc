using System.Text.Json.Serialization;
using ToSic.Eav.Apps;
using ToSic.Sxc.Web.Sys.Url;
using ToSic.Sys.Utils;

namespace ToSic.Sxc.Edit.Toolbar.Sys;

/// <summary>
/// Serializable object providing information about the toolbar context - what App, zone and custom information.
/// </summary>
/// <remarks>
/// The object is serialized as json, which is why it has the `[JsonPropertyNames]`
/// </remarks>
[ShowApiWhenReleased(ShowApiMode.Never)]
internal class ToolbarContext: IAppIdentity
{
    private const string CtxZone = "context:zoneId";
    private const string CtxApp = "context:appId";
    private const int NotInitialized = -7007;

    [JsonPropertyName("zoneId")]
    public int ZoneId { get; init; } = NotInitialized;

    [JsonPropertyName("appId")]
    public int AppId { get; init; } = NotInitialized;

    /// <summary>
    /// Custom / override the entire context with something else.
    /// </summary>
    [JsonPropertyName("custom")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Custom { get; init; }

    /// <summary>
    /// Convert to rule-string (resembling url parameters) to merge with other parameters.
    /// </summary>
    /// <returns></returns>
    public string? ToRuleString()
        => Custom.HasValue()
                ? Custom
                : UrlParts.ConnectParameters(
                    $"{CtxZone}={ZoneId}",
                    $"{CtxApp}={AppId}"
                );

}