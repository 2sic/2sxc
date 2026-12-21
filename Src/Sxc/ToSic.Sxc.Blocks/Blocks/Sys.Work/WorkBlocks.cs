using ToSic.Eav.Apps.Sys;
using ToSic.Eav.Context.Sys.ZoneCulture;
using ToSic.Eav.Data.Sys.Entities;

namespace ToSic.Sxc.Blocks.Sys.Work;

[ShowApiWhenReleased(ShowApiMode.Never)]
public class WorkBlocks(IZoneCultureResolver cultureResolver)
    : ServiceWithSetup<IAppDataContext>("SxS.Blocks", connect: [cultureResolver])
{
    /// <summary>
    /// 
    /// </summary>
    /// <returns>Will always return an object, even if the group doesn't exist yet. The .Entity would be null then</returns>
    public BlockConfiguration GetBlockConfig(Guid contentGroupGuid)
    {
        var l = Log.Fn<BlockConfiguration>($"get CG#{contentGroupGuid}");
        var groupEntity = MyOptions.AppReader.List
            .TryGetOne(contentGroupGuid)
            .KeepIfTypeIs(AppConstants.ContentGroupTypeName);
        var found = groupEntity != null;
        var result = found
            ? new BlockConfiguration(entity: groupEntity,
                    appIdentity: MyOptions,
                    previewViewEntity: null,
                    languageCode: cultureResolver.CurrentCultureCode,
                    parentLog: Log)
            : new(entity: null,
                appIdentity: MyOptions,
                previewViewEntity: null,
                languageCode: cultureResolver.CurrentCultureCode,
                parentLog: Log)
            {
                DataIsMissing = true
            };
        return l.Return(result, found ? "found" : "missing");
    }


    public BlockConfiguration GetOrGeneratePreviewConfig(IBlockIdentifier blockId)
    {
        var l = Log.Fn<BlockConfiguration>($"grp#{blockId.Guid}, preview#{blockId.PreviewViewGuid}");
        // Return a "faked" ContentGroup if it does not exist yet (with the preview templateId)
        var createTempBlockForPreview = blockId.Guid == Guid.Empty;
        l.A($"{nameof(createTempBlockForPreview)}:{createTempBlockForPreview}");
        var result = createTempBlockForPreview
            ? new(entity: null,
                appIdentity: MyOptions,
                previewViewEntity: MyOptions.Data.List.TryGetOne(blockId.PreviewViewGuid),
                languageCode: cultureResolver.CurrentCultureCode,
                parentLog: Log
            )
            {
                BlockIdentifierOrNull = blockId
            }
            : GetBlockConfig(blockId.Guid) with
            {
                BlockIdentifierOrNull = blockId,
            };
        return l.Return(result);
    }
}
