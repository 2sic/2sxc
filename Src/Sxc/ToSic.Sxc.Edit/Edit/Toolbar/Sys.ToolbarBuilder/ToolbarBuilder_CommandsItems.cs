using ToSic.Sxc.Edit.Toolbar.Sys.Rules;
using static ToSic.Sxc.Edit.Toolbar.Sys.EntityEditInfo;
using static ToSic.Sxc.Edit.Toolbar.Sys.Rules.ToolbarRuleOps;


namespace ToSic.Sxc.Edit.Toolbar.Sys.ToolbarBuilder;

partial record ToolbarBuilder
{
    public IToolbarBuilder Delete(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null)
    {
        // Set default operation based on what toolbar is used
        var isDefToolbar = FindRule<ToolbarRuleToolbar>()?.IsDefault ?? false;
        var defOp = isDefToolbar ? OprModify : OprAdd;

        var pars = this.PreCleanParams(tweak, defOp: defOp, operation: operation, ui: ui, uiMerge: "show=true", parameters: parameters);

        return this.AddEntityRule(ActionNames.Delete, target, pars,
            propsKeep: [KeyTitle, KeyEntityId, KeyEntityGuid]);
    }

    public IToolbarBuilder Edit(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        object? prefill = null,
        string? operation = null)
    {
        var pars = this.PreCleanParams(tweak, defOp: OprAdd, operation: operation, ui: ui, parameters: parameters, prefill: prefill);
        return this.AddEntityRule(ActionNames.Edit, target, pars, propsSkip: [KeyEntityGuid, KeyTitle, KeyPublished]);
    }

    public IToolbarBuilder New(
        object? target = null,
        NoParamOrder npo = default,
        object? contentType = null,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        object? prefill = null,
        string? operation = null)
    {
        var pars = this.PreCleanParams(tweak, defOp: OprAdd, operation: operation, ui: ui, parameters: parameters, prefill: prefill);

        var contentTypeName =
            contentType as string                           // contentType as string
            ?? (contentType as IContentType)?.NameId        // contentType as IContentType
            ?? (contentType as Type)?.Name                  // contentType as .net Type
            ?? target as string;                            // fallback and oldest implementation, where the contentType was passed as target

        return this.AddEntityRule(verb: ActionNames.New,
            target: target,
            pars: pars,
            propsSkip: [KeyEntityGuid, KeyEntityId, KeyTitle, KeyPublished],
            contentType: contentTypeName
        );
    }



    public IToolbarBuilder Publish(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        string? operation = null)
    {
        var pars = this.PreCleanParams(tweak, defOp: OprAdd, operation: operation, ui: ui, parameters: parameters);

        return this.AddEntityRule(ActionNames.Publish, target, pars,
            propsKeep: [KeyEntityId, KeyPublished, KeyIndex, KeyUseModule]);
    }


    /// <inheritdoc />
    public IToolbarBuilder Metadata(
        object target,
        string? contentTypes = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? ui = null,
        object? parameters = null,
        object? prefill = null,
        string? operation = null,
        string? context = null)
    {
        var l = Log.Fn<IToolbarBuilder>();
        var pars = this.PreCleanParams(tweak, defOp: OprAdd, operation: operation, ui: ui, parameters: parameters, prefill: prefill);

        // Note: DO NOT check the target, as here an IAsset is absolutely valid
        // TargetCheck(target);

        var mdsToAdd = new ToolbarMetadataBuilder(Log)
            .GenerateRules(builder: this, target: target, contentTypes: contentTypes, context: context, pars: pars);

        return l.ReturnAsOk(this.AddInternal(mdsToAdd));
    }

    /// <inheritdoc />
    public IToolbarBuilder Copy(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        string? contentType = null,
        object? ui = null,
        object? parameters = null,
        object? prefill = null,
        string? operation = null,
        string? context = null)
    {
        var pars = this.PreCleanParams(tweak, defOp: OprAdd, operation: operation, ui: ui, parameters: parameters, prefill: prefill);

        return this.AddEntityRule(ActionNames.Copy, target, pars, propsKeep: [KeyEntityId, KeyContentType],
            contentType: contentType);
    }


    public IToolbarBuilder Data(
        object? target = null,
        NoParamOrder npo = default,
        Func<ITweakButton, ITweakButton>? tweak = default,
        object? filter = null,
        object? ui = null,
        object? parameters = null,
        string? operation = null
    )
    {
        var pars = this.PreCleanParams(tweak, defOp: OprAdd, operation: operation, ui: ui, parameters: parameters, filter: filter);

        return this.AddEntityRule(ActionNames.Data, target, pars, propsKeep: [KeyContentType], contentType: target as string);
    }
        
}