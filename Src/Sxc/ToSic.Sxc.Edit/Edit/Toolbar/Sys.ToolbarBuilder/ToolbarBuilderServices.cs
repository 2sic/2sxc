using ToSic.Eav.Apps;
using ToSic.Sxc.Code.Context.Sys;

namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

/// <summary>
/// Special case of child services; grouped together to make cloning the main object easier.
/// </summary>
[ShowApiWhenReleased(ShowApiMode.Never)]
public sealed record ToolbarBuilderServices(
    LazySvc<ToolbarButtonDecoratorHelper> ToolbarButtonHelper,
    LazySvc<IAppsCatalog> AppsCatalog,
    Ctx<ICodeContext> ExCtx)
    : DependenciesBase(connect: [ToolbarButtonHelper, AppsCatalog])
{
    [field: AllowNull, MaybeNull]
    internal ToolbarBuilderUtilities Utils => field ??= new();
}