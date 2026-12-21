using System.Net.Http;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Parsing;
using Serilog.Sinks.OpenTelemetry;
using ILogger = Microsoft.Extensions.Logging.ILogger;

namespace ToSic.Sxc.Dnn.Aspire;

// Keep DNN's MEL 8 and configuration assemblies. Use only Serilog's batched OTLP
// transport, with a private logger owned and disposed by the host's provider.
internal sealed class AspireLoggerProvider : ILoggerProvider
{
    private readonly Logger _sink = new LoggerConfiguration()
        .MinimumLevel.Verbose()
        .WriteTo.OpenTelemetry(options =>
        {
            options.Protocol = OtlpProtocol.HttpProtobuf;
            options.Endpoint = "http://127.0.0.1:4318";
            options.ResourceAttributes = new Dictionary<string, object> { ["service.name"] = "2sxc-dnn" };
            options.HttpMessageHandler = new HttpClientHandler { AllowAutoRedirect = false, UseProxy = false };
            options.BatchingOptions.BatchSizeLimit = 256;
            options.BatchingOptions.QueueLimit = 4096;
            options.BatchingOptions.BufferingTimeLimit = TimeSpan.FromSeconds(1);
            options.BatchingOptions.RetryTimeLimit = TimeSpan.FromSeconds(2);
        }, ignoreEnvironment: true)
        .CreateLogger();

    public ILogger CreateLogger(string categoryName) => new AspireLogger(_sink, categoryName);

    public void Dispose() => _sink.Dispose();

    private sealed class AspireLogger(Logger sink, string category) : ILogger
    {
        private static readonly MessageTemplate Template = new MessageTemplateParser().Parse("{Message:l}");

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (!IsEnabled(logLevel))
                return;

            var activity = DnnRequestTrace.Current(sink);
            // MEL and Serilog levels share the six values Trace/Verbose through Critical/Fatal.
            var entry = new LogEvent(DateTimeOffset.UtcNow, (LogEventLevel)logLevel, exception, Template,
                [
                    new(Constants.SourceContextPropertyName, new ScalarValue(category)),
                    new("Message", new ScalarValue(formatter(state, exception)))
                ], activity?.TraceId ?? default, activity?.SpanId ?? default);

            // Copy the detached scalar fields from MelLogFactory before the request ends.
            if (state is IEnumerable<KeyValuePair<string, object?>> fields)
                foreach (var field in fields)
                    if (field.Key is not ("{OriginalFormat}" or "Message") &&
                        field.Value is string or bool or int or long or double or DateTime)
                        entry.AddPropertyIfAbsent(new(field.Key, new ScalarValue(field.Value)));

            sink.Write(entry);
        }
    }
}
