using System.Runtime.CompilerServices;
using ToSic.Eav.DataSource;
using ToSic.Eav.Models;
using ToSic.Sxc.Apps;
using ToSic.Sxc.Code;
using ToSic.Sxc.Code.Context.Sys;
using ToSic.Sxc.Code.Sys;
using ToSic.Sxc.Code.Sys.CodeApi;
using ToSic.Sxc.Code.Sys.CodeRunHelpers;
using ToSic.Sxc.Context;
using ToSic.Sxc.Data;
using ToSic.Sxc.Data.Sys.Factory;
using ToSic.Sxc.Services;
using ToSic.Sxc.Services.Sys;

using ToSic.Sys.Code.Help;
using ToSic.Sys.Exceptions;

namespace Custom.Hybrid;

/// <summary>
/// Base class for v16 [Typed](xref:NetCode.TypedCode.Index) CSharp files.
/// Use it to create custom CS code in your App.
/// 
/// It provides the <see cref="ServiceKit16"/> on property `Kit` which contains all the popular services to create amazing stuff.
/// </summary>
/// <remarks>
/// Important: This is very different from Razor12 or Razor14, as it doesn't rely on `dynamic` code.
/// Be aware of this since the APIs are very different - see [Typed Code](xref:NetCode.TypedCode.Index).
/// </remarks>
[PublicApi]
public abstract class CodeTyped : CustomCodeBase, IHasCodeLog, ITypedCode16, ICompatibilityLevel
{

    #region Constructor / Setup

    /// <summary>
    /// Main constructor.
    /// Doesn't have parameters so it can easily be inherited.
    /// </summary>
    protected CodeTyped() : base("Cst.CodeTy") { }

    /// <inheritdoc cref="IHasCodeLog.Log" />
    public new ICodeLog Log => CompileCodeHlp.CodeLog;

    /// <inheritdoc cref="IGetService.GetService{TService}"/>
    public TService GetService<TService>() where TService : class
        => CodeApi().GetService<TService>();

    /// <inheritdoc cref="ITypedCode16.GetService{TService}(NoParamOrder, string?)"/>
    // ReSharper disable once MethodOverloadWithOptionalParameter
    public TService GetService<TService>(NoParamOrder npo = default, string? typeName = default) where TService : class
        => AppCodeGetNamedServiceHelper.GetService<TService>(owner: this, CodeHelper.Specs, typeName);

    [field: AllowNull, MaybeNull]
    private CodeHelperTypedData CodeHelper
        => field ??= new(helperSpecs: new(CodeRootOrError(), false, "c# code file"));

    [PrivateApi]
    int ICompatibilityLevel.CompatibilityLevel => CompatibilityLevels.CompatibilityLevel16;

    #endregion

    /// <inheritdoc cref="IHasKit{TServiceKit}.Kit"/>
    [field: AllowNull, MaybeNull]
    public ServiceKit16 Kit => field ??= CodeApi().ServiceKit16;

    private ICodeTypedApiHelper CodeApi([CallerMemberName] string? propName = default)
        => _codeApi ??= CodeRootOrError(propName).GetTypedApi();
    private ICodeTypedApiHelper? _codeApi;

    private ICodeContext CodeRootOrError([CallerMemberName] string? propName = default)
        => ExCtxOrNull
           ?? throw new ExceptionWithHelp(new CodeHelp
               {
                   Name = "get-kit-without-code-root",
                   Detect = "todo",
                   UiMessage =
                       $"Can't access properties such as {propName}, because the Code-Context is not known. " +
                       $"This is typical in code which is in the **AppCode** folder. " +
                       $"Make sure the caller of the code uses GetService<{GetType().Name}>() to create the object - " +
                       $"like 'var {GetType().Name}Svc = GetService<{GetType().Name}>()'.",
               },
#pragma warning disable CA2208
               new ArgumentNullException(nameof(Kit)));
#pragma warning restore CA2208


    #region Stuff added by Code12

    [PrivateApi("Not yet ready")]
    [ShowApiWhenReleased(ShowApiMode.Never)]
    public IDevTools DevTools => CodeHelper.DevTools;

    #endregion


    #region Link and Edit
    /// <inheritdoc cref="IDynamicCodeDocs.Link" />
    public ILinkService Link => CodeApi().Link;

    #endregion


    #region SharedCode - must also map previous path to use here

    /// <inheritdoc />
    [PrivateApi]
    string IGetCodePath.CreateInstancePath { get; set; } = null!;

    /// <inheritdoc cref="ITypedCode16.GetCode"/>
    [PrivateApi("Hidden, as not supported any more going forward")]
    public dynamic? GetCode(string path, NoParamOrder npo = default, string? className = default)
        => CompileCodeHlp.GetCode(ExCtxOrNull!.GetDynamicApi(), path: path, className: className);


    #endregion


    #region New App, Settings, Resources

    /// <inheritdoc />
    public IAppTyped App => CodeApi().AppTyped;

    /// <inheritdoc cref="ITypedApi.AllResources" />
    public ITypedStack AllResources => CodeHelper.AllResources;

    /// <inheritdoc cref="ITypedApi.AllSettings" />
    public ITypedStack AllSettings => CodeHelper.AllSettings;


    public IDataSource MyData => CodeApi().Data;

    #endregion

    #region My... Stuff

    public ITypedItem MyItem => CodeHelper.MyItem;

    public IEnumerable<ITypedItem> MyItems => CodeHelper.MyItems;

    public ITypedItem MyHeader => CodeHelper.MyHeader;

    #endregion


    #region As Conversions

    /// <inheritdoc cref="ITypedApi.AsItem" />
    public ITypedItem AsItem(object data, NoParamOrder npo = default, bool? propsRequired = default)
        => CodeApi().Cdf.AsItem(data, new() { ItemIsStrict = propsRequired ?? true })!;

    /// <inheritdoc cref="ITypedApi.AsItems" />
    public IEnumerable<ITypedItem> AsItems(object list, NoParamOrder npo = default, bool? propsRequired = default)
        => CodeApi().Cdf.AsItems(list, new() { ItemIsStrict = propsRequired ?? true });

    /// <inheritdoc cref="ITypedApi.AsEntity" />
    public IEntity AsEntity(ICanBeEntity thing)
        => CodeApi().Cdf.AsEntity(thing);

    /// <inheritdoc cref="ITypedApi.AsTyped" />
    public ITyped AsTyped(object original, NoParamOrder npo = default, bool? propsRequired = default)
        => CodeApi().Cdf.AsTyped(original, new() { EntryPropIsRequired = false, ItemIsStrict = propsRequired ?? true })!;

    /// <inheritdoc cref="ITypedApi.AsTypedList" />
    public IEnumerable<ITyped> AsTypedList(object list, NoParamOrder npo = default, bool? propsRequired = default)
        => CodeApi().Cdf.AsTypedList(list, new() { EntryPropIsRequired = false, ItemIsStrict = propsRequired ?? true })!;

    /// <inheritdoc cref="ITypedApi.AsStack" />
    public ITypedStack AsStack(params object[] items)
        => CodeApi().Cdf.AsStack(items);

    /// <inheritdoc cref="ITypedApi.AsStack{T}" />
    public T AsStack<T>(params object[] items)
        where T : class, IModelFromData, new()
        => CodeApi().Cdf.AsStack<T>(items);

    #endregion

    [PrivateApi("Not useful in code files, hidden v22.04")]
    [ShowApiWhenReleased(ShowApiMode.Never)]
    public ITypedRazorModel MyModel => new TypedRazorModel(CodeHelper.Specs, null);

    #region MyContext & UniqueKey

    /// <inheritdoc cref="ITypedApi.MyContext" />
    public ICmsContext MyContext => CodeApi().CmsContext;

    /// <inheritdoc cref="ITypedApi.MyPage" />
    public ICmsPage MyPage => CodeApi().CmsContext.Page;

    /// <inheritdoc cref="ITypedApi.MyUser" />
    public ICmsUser MyUser => CodeApi().CmsContext.User;

    /// <inheritdoc cref="ITypedApi.MyView" />
    public ICmsView MyView => CodeApi().CmsContext.View;

    /// <inheritdoc cref="ITypedApi.UniqueKey" />
    public string UniqueKey => Kit.Key.UniqueKey;

    #endregion


    #region As / AsList WIP v17

    private ICodeDataFactory Cdf => field ??= ExCtx.Cdf;

    /// <inheritdoc />
    public T As<T>(object source, NoParamOrder npo = default)
        where T : class, IModelFromData
        => Cdf.AsCustom<T>(source: source, npo: npo)!;

    /// <inheritdoc />
    public IEnumerable<T> AsList<T>(object source, NoParamOrder npo = default, bool nullIfNull = default)
        where T : class, IModelFromData
        => Cdf.AsCustomList<T>(source, npo, nullIfNull);

    #endregion

    #region Customize

    /// <summary>
    /// Helper to create typed objects for App, View etc. - mainly for custom base classes in `AppCode`
    /// </summary>
    /// <remarks>
    /// * Introduced in v17.03 (beta)
    /// * Stable and ready for production in v18.00
    /// </remarks>
    [ShowApiWhenReleased(ShowApiMode.Never)]
    [field: AllowNull, MaybeNull]
    protected ICodeCustomizer Customize
        => field ??= ExCtx.GetService<ICodeCustomizer>(reuse: true);

    #endregion

}