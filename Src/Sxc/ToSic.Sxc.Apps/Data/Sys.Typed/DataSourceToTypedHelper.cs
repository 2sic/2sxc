using ToSic.Eav.Models.Sys;
using ToSic.Sxc.Data.Sys.Factory;
using static ToSic.Eav.DataSource.DataSourceConstants;

namespace ToSic.Sxc.Data.Sys.Typed;
internal class DataSourceToTypedHelper(ICodeDataFactory cdf, IDataSource dataSource, ILog? parentLog) : HelperBase(parentLog, "Sxc.Ds2Typ")
{

    internal IEnumerable<T>? GetAllShared<T>(string? typeName, bool nullIfNotFound, bool useDefaultIfNameNotSetAndNotFound)
        where T : class, IModelFromData
    {
        var autoUseDefault = typeName == null && useDefaultIfNameNotSetAndNotFound;

        var streamNames = typeName == null
            ? ModelStreamNames.GetStreamNameList<T>()
            : autoUseDefault
                ? [typeName, StreamDefaultName]
                : [typeName];

        // Get the list - will be null if not found
        IDataStream? list = null;
        foreach (var name in streamNames)
            list ??= dataSource.GetStream(name, nullIfNotFound: true);

        // New for queries - which may use a type name but still expect to use the default stream
        if (list == null && autoUseDefault)
            list ??= dataSource.GetStream(StreamDefaultName, nullIfNotFound: true);

        // If we didn't find anything yet, then we must now try to re-access the stream
        // but in a way which will throw an exception with the expected stream names
        if (list == null && !nullIfNotFound)
            list = dataSource.GetStream(string.Join(",", streamNames), nullIfNotFound: false);

        return list == null
            ? null
            : cdf.AsCustomList<T>(source: list, npo: default, nullIfNull: nullIfNotFound);
    }

    public T? GetOne<T>(int id, bool skipTypeCheck)
        where T : class, IModelFromData
        => cdf.GetOne<T>(() => dataSource.List.GetOne(id), id, skipTypeCheck);

    public T? GetOne<T>(Guid guid, bool skipTypeCheck)
        where T : class, IModelFromData
        => cdf.GetOne<T>(() => dataSource.List.GetOne(guid), guid, skipTypeCheck);

    public T? TryGetOne<T>(int id, bool skipTypeCheck)
        where T : class, IModelFromData
        => cdf.GetOne<T>(() => dataSource.List.TryGetOne(id), id, skipTypeCheck);   // Note: returns null if contents was null

    public T? TryGetOne<T>(Guid guid, bool skipTypeCheck)
        where T : class, IModelFromData
        => cdf.GetOne<T>(() => dataSource.List.TryGetOne(guid), guid, skipTypeCheck);   // Note: returns null if contents was null
}
