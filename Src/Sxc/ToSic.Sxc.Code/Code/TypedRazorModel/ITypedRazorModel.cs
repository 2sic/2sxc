using ToSic.Razor.Blade;
using ToSic.Sxc.Adam;
using ToSic.Sxc.Cms.Data;
using ToSic.Sxc.Data;
using ToSic.Sxc.Edit.Toolbar;

namespace ToSic.Sxc.Code;

/// <summary>
/// Object in partial Razor files to access parameters handed in.
/// Example caller:
///
/// ```c#
/// @Html.Partial(someFile, new { blogPost, file = mainFile, title = "hello" }
/// ```
///
/// Example partial:
///
/// ```c#
/// var blogPost = MyModel.Item("BlogPost");
/// var file = MyModel.File("File");
/// var title = MyModel.String("Title");
/// ```
///
/// > [!TIP]
/// > The common data types such as `string` or <see cref="ITypedItem"/> have methods to quickly get them in the desired type.
/// > This allows things such as `var message = MyModel.String("Message");`
/// > For less common types you'll need to use <see cref="Get"/> and cast it as needed, like this:
/// > `string message = MyModel.Get("Message");`.
/// </summary>
/// <remarks>Introduced in v16.02</remarks>
[PublicApi]
public interface ITypedRazorModel: IHasKeys
{
    #region Check if parameters were supplied

    /// <inheritdoc cref="IHasKeys.ContainsKey"/>
    new bool ContainsKey(string name);


    /// <inheritdoc cref="IHasKeys.Keys"/>
    new IEnumerable<string> Keys(NoParamOrder npo = default, IEnumerable<string>? only = default);
        
    #endregion

    #region Get

    /// <summary>
    /// Will get the value and return as object, since the type isn't known. 
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="required">throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired)</param>
    /// <returns>Object if found, `null` if not found.</returns>
    object? Get(string name, NoParamOrder npo = default, bool? required = default);

    /// <summary>
    /// Will get the value and return as type T as specified.
    /// </summary>
    /// <typeparam name="T">The returned type</typeparam>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The fallback value. If provided, the type is automatically determined.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is provided which is not the `default`.
    /// So like `Get&lt;string&gt;(..., fallback: false)` can't be detected, but `..., fallback: "hello"` can.
    /// </param>
    /// <returns>Object of type T if found, `null` if not found.</returns>
    T? Get<T>(string name, NoParamOrder npo = default, T? fallback = default, bool? required = default);

    /// <summary>
    /// Get the value of a single object of specified type - usually something complex which will only be passed in once.
    /// </summary>
    /// <remarks>
    /// * New in v23.
    /// </remarks>
    /// <typeparam name="T">The type to retrieve.</typeparam>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The fallback value. If provided, the type is automatically determined.</param>
    /// <param name="required">throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired)</param>
    /// <returns>Object of type T if found, a provided `fallback` if not found, or `null` if required is `false`.</returns>
    /// <exception cref="ArgumentException">Thrown if the required value is missing and `required` is not explicitly `false`.</exception>
    T? Get<T>(NoParamOrder npo = default, T? fallback = default, bool? required = default) where T : class;

    #endregion

    #region Code (new 16.05)

    /// <summary>
    /// Get code forwarded to the current razor.
    /// Code was usually created in the caller using `GetCode(...)` and may need to be passed around.
    /// </summary>
    /// <remarks>>
    /// IMPORTANT
    /// As of 2026-12 it's used extensively in the tutorials for background plumbing.
    /// This is probably the most - and possibly only use case.
    /// We removed all in 2026-12-11, so we will probably drop it here soon as well.
    /// </remarks>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">A fallback to use if not found - not commonly used here.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is not `null`.
    /// </param>
    /// <returns>The resulting object is `dynamic` which is necessary for making calls to methods etc.</returns>
    /// <remarks>New in 16.05</remarks>
    [PrivateApi("Deprecated in v22.03 - I don't think there is use for this; hide for now; remove ca. v23 or v24")]
    dynamic? Code(string name, NoParamOrder npo = default, object? fallback = default, bool? required = default);

    #endregion

    #region Simple Values: String / Bool / Guid / DateTime

    /// <summary>
    /// Will get the value and return in the desired type.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is not `null`.
    /// </param>
    /// <returns>typed result if found, `null` if not found.</returns>
    string? String(string name, NoParamOrder npo = default, string? fallback = default, bool? required = default);

    /// <summary>
    /// Will get the value and return in the desired type.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is set / not `null`.
    /// </param>
    /// <returns>typed result if found, false if not found.</returns>
    bool Bool(string name, NoParamOrder npo = default, bool? fallback = default, bool? required = default);

    /// <summary>
    /// Will get the value and return in the desired type.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is set / not `null`.
    /// </param>
    /// <returns>typed result if found, empty-guid if not found.</returns>
    Guid Guid(string name, NoParamOrder npo = default, Guid? fallback = default, bool? required = default);


    /// <summary>
    /// Will get the value and return in the desired type.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is set / not `null`.
    /// </param>
    /// <returns>typed result if found, default-date if not found.</returns>
    DateTime DateTime(string name, NoParamOrder npo = default, DateTime? fallback = default, bool? required = default);

    #endregion

    #region Numbers

    /// <summary>
    /// Will get the value and return in the desired type.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is not `null`.
    /// </param>
    /// <returns>int result if found, `0` if not found/convertible.</returns>
    /// <exception cref="ArgumentException">if the name is not found and no fallback provided and required not false</exception>
    int Int(string name, NoParamOrder npo = default, int? fallback = default, bool? required = default);

    /// <summary>
    /// Will get the value and return in the desired type.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is not `null`.
    /// </param>
    /// <returns>int result if found, `0` if not found/convertible.</returns>
    /// <exception cref="ArgumentException">if the name is not found and no fallback provided and required not false</exception>
    float Float(string name, NoParamOrder npo = default, float? fallback = default, bool? required = default);

    /// <summary>
    /// Will get the value and return in the desired type.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is not `null`.
    /// </param>
    /// <returns>int result if found, `0` if not found/convertible.</returns>
    /// <exception cref="ArgumentException">if the name is not found and no fallback provided and required not false</exception>
    double Double(string name, NoParamOrder npo = default, double? fallback = default, bool? required = default);

    /// <summary>
    /// Will get the value and return in the desired type.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is not `null`.
    /// </param>
    /// <returns>int result if found, `0` if not found/convertible.</returns>
    /// <exception cref="ArgumentException">if the name is not found and no fallback provided and required not false</exception>
    decimal Decimal(string name, NoParamOrder npo = default, decimal? fallback = default, bool? required = default);

    #endregion

    #region ADAM: File/Files, Folder/Folders

    /// <summary>
    /// Will get the value if specified.
    /// If the value is a list of files, then this will only return the first one.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is set / not `null`.
    /// </param>
    /// <returns>typed result if found, `null` if not found.</returns>
    IFile? File(string name, NoParamOrder npo = default, IFile? fallback = default, bool? required = default);

    /// <summary>
    /// Will get the value if specified.
    /// If the value is a single file, will return a list containing that file.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is set / not `null`.
    /// </param>
    /// <returns>typed result if found, empty-list if not found.</returns>
    IEnumerable<IFile>? Files(string name, NoParamOrder npo = default, IEnumerable<IFile>? fallback = default, bool? required = default);

    /// <summary>
    /// Will get the value if specified.
    /// If the value is a list of folders, then this will only return the first one.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is set / not `null`.
    /// </param>
    /// <returns>typed result if found, `null` if not found.</returns>
    IFolder? Folder(string name, NoParamOrder npo = default, IFolder? fallback = default, bool? required = default);

    /// <summary>
    /// Will get the value if specified.
    /// If the value is a single folder, will return a list containing that folder.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is set / not `null`.
    /// </param>
    /// <returns>typed result if found, empty-list if not found.</returns>
    IEnumerable<IFolder>? Folders(string name, NoParamOrder npo = default, IEnumerable<IFolder>? fallback = default, bool? required = default);

    #endregion

    #region Complex Data like Gps

    /// <summary>
    /// Will get the value and return in the desired type.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is not `null`.
    /// </param>
    /// <returns><see cref="GpsCoordinates"/> if found, null if not found/convertible.</returns>
    /// <exception cref="ArgumentException">if the name is not found and no fallback provided and required not false</exception>
    /// <remarks>
    /// Added in 17.08
    /// </remarks>
    GpsCoordinates? Gps(string name, NoParamOrder npo = default, GpsCoordinates? fallback = default, bool? required = default);

    #endregion

    //#region Stacks

    ///// <summary>
    ///// Get a stack which was passed to this
    ///// </summary>
    ///// <param name="name"></param>
    ///// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    ///// <param name="fallback"></param>
    ///// <param name="required"></param>
    ///// <returns></returns>
    //ITypedStack Stack(string name, NoParamOrder npo = default, ITypedStack fallback = default, bool? required = default);

    //#endregion

    #region Item / Entity

    /// <summary>
    /// Will get the value if specified.
    /// If the value is a list of items, then this will only return the first one.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is set / not `null`.
    /// </param>
    /// <returns>typed result if found, `null` if not found.</returns>
    ITypedItem? Item(string name, NoParamOrder npo = default, ITypedItem? fallback = default, bool? required = default);

    /// <summary>
    /// Will get the value if specified.
    /// If the value is a single item, will return a list containing that item.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is set / not `null`.
    /// </param>
    /// <returns>typed result if found, empty-list if not found.</returns>
    IEnumerable<ITypedItem>? Items(string name, NoParamOrder npo = default, IEnumerable<ITypedItem>? fallback = default, bool? required = default);

    /// <summary>
    /// Will get the value being a toolbar as specified.
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is set / not `null`.
    /// </param>
    /// <returns>typed result if found, `null` if not found</returns>
    IToolbarBuilder? Toolbar(string name, NoParamOrder npo = default, IToolbarBuilder? fallback = default, bool? required = default);

    #endregion

    #region HtmlTags

    /// <summary>
    /// Will get the value being an `IHtmlTag` as specified (RazorBlade objects)
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is not `null`.
    /// </param>
    /// <returns>typed result if found, `null` if not found</returns>
    IHtmlTag? HtmlTag(string name, NoParamOrder npo = default, IHtmlTag? fallback = default,
        bool? required = default);

    /// <summary>
    /// Will get the value being an list (IEnumerable) of `IHtmlTag` as specified (RazorBlade objects)
    /// </summary>
    /// <param name="name">Property name on the passed in data object</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="fallback">The optional fallback value.</param>
    /// <param name="required">
    /// Throw error if `name` doesn't exist, see [](xref:NetCode.Conventions.PropertiesRequired).
    /// It is automatically `false` if a `fallback` is not `null`.
    /// </param>
    /// <returns>typed result if found, `null` if not found</returns>
    IEnumerable<IHtmlTag>? HtmlTags(string name, NoParamOrder npo = default,
        IEnumerable<IHtmlTag>? fallback = default, bool? required = default);

    #endregion

    /// <summary>
    /// Gets a service of the specified type. Either the one passed in, or a freshly generated one if none was found.
    /// </summary>
    /// <remarks>
    /// * New in v23.
    /// </remarks>
    /// <typeparam name="TService">The type of service to retrieve.</typeparam>
    /// <param name="name">The _optional_ name of the service as it was passed into the parameters.</param>
    /// <param name="npo">see [](xref:NetCode.Conventions.NamedParameters)</param>
    /// <param name="required">Whether the service is required - if `false` will return null, otherwise will create a new one if none was passed in.</param>
    /// <returns>The service instance when available; otherwise, <see langword="null"/>.</returns>
    /// <exception cref="ArgumentException">Thrown if no service was passed in and `required` is explicitly `true`.</exception>
    TService? GetService<TService>(string? name = default, NoParamOrder npo = default, bool? required = default) where TService : class;


}
