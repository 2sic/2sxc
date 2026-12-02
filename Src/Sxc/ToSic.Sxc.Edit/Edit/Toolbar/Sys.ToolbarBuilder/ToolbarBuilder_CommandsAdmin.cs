namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

partial record ToolbarBuilder
{
        
    public IToolbarBuilder App(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddAdminAction(ActionNames.App, ui, parameters, operation, target, tweak);

    public IToolbarBuilder AppImport(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddAdminAction(ActionNames.AppImport, ui, parameters, operation, target, tweak);

    public IToolbarBuilder AppResources(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddAdminAction(ActionNames.AppResources, ui, parameters, operation, target, tweak);

    public IToolbarBuilder AppSettings(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddAdminAction(ActionNames.AppSettings, ui, parameters, operation, target, tweak);

    public IToolbarBuilder Apps(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddAdminAction(ActionNames.Apps, ui, parameters, operation, target, tweak);

    public IToolbarBuilder System(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddAdminAction(ActionNames.System, ui, parameters, operation, target, tweak);


    public IToolbarBuilder Insights(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddAdminAction(ActionNames.Insights, ui, parameters, operation, target, tweak);
}