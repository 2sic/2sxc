using ToSic.Eav.Metadata;
using ToSic.Sxc.Data.Sys.Factory;
using ToSic.Sxc.Data.Sys.Typed;

namespace ToSic.Sxc.Apps.Sys.AppTyped;

// NOTE: not connecting Logs at the moment, and probably never needed
// as we're reworking it
// Remove the comment if it's finalized, otherwise if connecting is still needed, ensure it happens.
// #ToDoReviewConnectLogs


internal class AppDataTyped(Eav.DataSources.App.Dependencies services, Generator<AppDataCrud, AppDataCrud.Options> appDataCrud)
    : Eav.DataSources.App(services), IAppDataTyped
{
    #region Setup - WIP, probably not needed any more in future

    /// <summary>
    /// Cdf Attachments and setup ToTypedHelper
    /// </summary>
    internal AppDataTyped Setup(ICodeDataFactory cdfConnected)
    {
        ToTypedHelper = new(cdfConnected, this, Log);
        return this;
    }

    #endregion



    #region Get Content Types

    IEnumerable<IContentType> IAppDataTyped.GetContentTypes()
        => AppReader.ContentTypes;

    IContentType? IAppDataTyped.GetContentType(string name)
        => AppReader.TryGetContentType(name);

    #endregion



    #region CRUD Data Operations

    private AppDataCrud Crud => field ??= appDataCrud.New(new(this, Reset));

    IEntity IAppDataTyped.Create(string contentTypeName, Dictionary<string, object?> values, string? userName, ITarget? target)
        => Crud.Create(contentTypeName, values, userName, target);

    IEnumerable<IEntity> IAppDataTyped.Create(string contentTypeName, IEnumerable<Dictionary<string, object?>> multiValues, string? userName)
        => Crud.Create(contentTypeName, multiValues, userName);

    void IAppDataTyped.Update(int entityId, Dictionary<string, object?> values, string? userName)
        => Crud.Update(entityId, values, userName);

    void IAppDataTyped.Delete(int entityId, string? userName)
        => Crud.Delete(entityId, userName);

    #endregion



    #region GetAll / GetOne

    [field: AllowNull, MaybeNull]
    private DataSourceToTypedHelper ToTypedHelper { get => field ?? throw new($"{nameof(ToTypedHelper)} not set"); set; }

    IEnumerable<T>? IAppDataTyped.GetAll<T>(NoParamOrder npo, string? typeName, bool nullIfNotFound)
        => ToTypedHelper.GetAllShared<T>(typeName, nullIfNotFound, false);

    T? IAppDataTyped.GetOne<T>(int id, NoParamOrder npo, bool skipTypeCheck)
        where T : class
        => ToTypedHelper.GetOne<T>(id: id, skipTypeCheck: skipTypeCheck);

    T? IAppDataTyped.GetOne<T>(Guid guid, NoParamOrder npo, bool skipTypeCheck)
        where T : class
        => ToTypedHelper.GetOne<T>(guid: guid, skipTypeCheck: skipTypeCheck);

    T? IAppDataTyped.TryGetOne<T>(int? id, NoParamOrder npo, bool skipTypeCheck)
        where T : class
        => id == null ? null : ToTypedHelper.TryGetOne<T>(id.Value, skipTypeCheck);

    T? IAppDataTyped.TryGetOne<T>(Guid? guid, NoParamOrder npo, bool skipTypeCheck)
        where T : class
        => guid == null ? null : ToTypedHelper.TryGetOne<T>(guid.Value, skipTypeCheck);

    #endregion

}
