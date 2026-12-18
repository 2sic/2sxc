using System.Diagnostics;
using System.Web;
using Serilog.Core;
using Serilog.Events;
using Serilog.Parsing;

namespace ToSic.Sxc.Dnn.Aspire;

internal static class DnnRequestTrace
{
    private static readonly MessageTemplate Template = new MessageTemplateParser().Parse("2sxc DNN request");

    // DnnStaticDi starts this activity. WebForms can lose Activity.Current between
    // Page_Load and PreRender. Reuse it for export only, without changing ambient state.
    internal static Activity? Current(Logger sink)
    {
        var current = Activity.Current;
        var context = HttpContext.Current;
        if (context == null)
            return current;

        var items = context.Items;
        lock (items.SyncRoot)
        {
            if (items[typeof(DnnRequestTrace)] is Activity request)
                return current ?? request;
            if (current?.OperationName != "ToSic.Dnn.Request")
                return current;

            // Register once even when several modules share the request. The owner
            // stops the activity, the demo only reports its interval to the OTLP sink.
            items[typeof(DnnRequestTrace)] = current;
            context.AddOnRequestCompleted(_ => Export(sink, current));
            return current;
        }
    }

    private static void Export(Logger sink, Activity request)
    {
        var end = request.Duration > TimeSpan.Zero
            ? request.StartTimeUtc + request.Duration
            : DateTime.UtcNow;
        sink.Write(new LogEvent(end, LogEventLevel.Information, null, Template,
            [
                new("SpanStartTimestamp", new ScalarValue(request.StartTimeUtc)),
                new("SpanKind", new ScalarValue(ActivityKind.Internal))
            ], request.TraceId, request.SpanId));
    }
}
