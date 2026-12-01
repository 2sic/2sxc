using ToSic.Sxc.Dnn.Code;
using ToSic.Sxc.Dnn.Run;
using ToSic.Sxc.Dnn.WebApi.Sys;
using ToSic.Sxc.Dnn.WebApi.Sys.HttpJson;

#pragma warning disable IDE0130
namespace Custom.Dnn;
#pragma warning restore IDE0130

/// <summary>
/// This is the base class for all custom API Controllers. <br/>
/// With this, your code receives the full context  incl. the current App, DNN, Data, etc.
/// </summary>
[PrivateApi("Deprecated; hidden in v22; previously public")]
[DnnLogExceptions]
[ConfigureJsonOnlyResponse, DefaultToNewtonsoftForHttpJson]
public abstract class Api12(string logSuffix) : Hybrid.Api12(logSuffix), IDynamicWebApi, IHasDnn
{
    protected Api12() : this("Dnn12") { }

    /// <inheritdoc cref="IHasDnn.Dnn"/>
    public IDnnContext Dnn => (ExCtx as IHasDnn)?.Dnn;
}