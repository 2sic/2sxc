namespace ToSic.Sxc.Edit.Toolbar.Sys;

internal interface IToolbarBuilderContext
{
    [PrivateApi("WIP / Debugging")]
    [ShowApiWhenReleased(ShowApiMode.Never)]
    ToolbarContext? GetContext();

    [PrivateApi("WIP 14.07.04")]
    [ShowApiWhenReleased(ShowApiMode.Never)]
    IToolbarBuilder Context(
        object target
    );
}
