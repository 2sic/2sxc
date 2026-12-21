namespace ToSic.Sxc.Blocks.Sys;

/// <inheritdoc />
/// <param name="ZoneId"><inheritdoc cref="ToSic.Eav.Apps.IZoneIdentity.ZoneId" path="/summary/node()" /></param>
/// <param name="AppId"><inheritdoc cref="ToSic.Eav.Apps.IAppIdentityLight.AppId" path="/summary/node()" /></param>
/// <param name="AppDebugNameId"><inheritdoc cref="IBlockIdentifier.AppDebugNameId" path="/summary/node()" /></param>
/// <param name="Guid"><inheritdoc cref="IBlockIdentifier.Guid" path="/summary/node()" /></param>
/// <param name="PreviewViewGuid"><inheritdoc cref="IBlockIdentifier.PreviewViewGuid" path="/summary/node()" /></param>
[ShowApiWhenReleased(ShowApiMode.Never)]
public record BlockIdentifier(
    int ZoneId,
    int AppId,
    string? AppDebugNameId,
    Guid Guid,
    Guid PreviewViewGuid)
    : IBlockIdentifier;