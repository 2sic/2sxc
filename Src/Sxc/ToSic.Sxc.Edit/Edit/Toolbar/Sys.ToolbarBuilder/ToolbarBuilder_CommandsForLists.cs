namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

partial record ToolbarBuilder
{
    public IToolbarBuilder Add(
        object? target = null,
        NoParamOrder npo = default,
        string? contentType = null,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddListRule(commandName: ActionNames.Add, target: target, npo: npo, contentType: contentType, ui: ui, parameters: parameters, operation: operation, tweak: tweak);

    public IToolbarBuilder AddExisting(
        object? target = null,
        NoParamOrder npo = default,
        string? contentType = null,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    )
    {
        // if we have a content-type, we must mix it in with the tweak...
        var tweakMixin = contentType == null
            ? null
            : new TweakButton.TweakButton().Parameters("contentType", contentType);
        return this.AddListRule(commandName: ActionNames.AddExisting, target: target, npo: npo, contentType: contentType,
            ui: ui, parameters: parameters, operation: operation, tweak: tweak, tweakMixin: tweakMixin);
    }

    public IToolbarBuilder List(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddListRule(commandName: ActionNames.List, target: target, npo: npo, contentType: null, ui: ui, parameters: parameters, operation: operation, tweak: tweak);


    public IToolbarBuilder MoveDown(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddListRule(commandName: ActionNames.MoveDown, target: target, npo: npo, contentType: null, ui: ui, parameters: parameters, operation: operation, tweak: tweak);

    public IToolbarBuilder MoveUp(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddListRule(commandName: ActionNames.MoveUp, target: target, npo: npo, contentType: null, ui: ui, parameters: parameters, operation: operation, tweak: tweak);

    public IToolbarBuilder Remove(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddListRule(commandName: ActionNames.Remove, target: target, npo: npo, contentType: null, ui: ui, parameters: parameters, operation: operation, tweak: tweak);

    public IToolbarBuilder Replace(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    ) => this.AddListRule(commandName: ActionNames.Replace, target: target, npo: npo, contentType: null, ui: ui, parameters: parameters, operation: operation, tweak: tweak);
}