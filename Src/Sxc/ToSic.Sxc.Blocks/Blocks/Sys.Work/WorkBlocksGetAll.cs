using ToSic.Eav.Apps.Sys;
using ToSic.Eav.Context.Sys.ZoneCulture;
using ToSic.Sxc.Blocks.Sys.Views;

namespace ToSic.Sxc.Blocks.Sys.Work;

[ShowApiWhenReleased(ShowApiMode.Never)]
public class WorkBlocksGetAll(IZoneCultureResolver cultureResolver, AppDataChain<WorkEntities> workEntities)
    : ServiceWithSetup<IAppDataContext>("SxS.Blocks", connect: [cultureResolver, workEntities])
{

    public ICollection<BlockConfiguration> AllWithView()
    {
        var appIdentity = MyOptions.PureIdentity();

        var result = workEntities
            .New(MyOptions)
            .Get(AppConstants.ContentGroupTypeName)
            .Select(b =>
            {
                var templateGuid = b.Children(ViewParts.ViewFieldInContentBlock)
                    .FirstOrDefault()
                    ?.EntityGuid;
                return templateGuid != null
                    ? new { Entity = b, ViewGuid = templateGuid }
                    : null;
            })
            .Where(p => p != null)
            .Select(p => new BlockConfiguration(p!.Entity, appIdentity, null, cultureResolver.CurrentCultureCode, Log))
            .ToListOpt();

        return result;
    }
}
