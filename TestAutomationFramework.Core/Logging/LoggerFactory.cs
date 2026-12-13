using Serilog;
using Serilog.Core;
using TestAutomationFramework.Core.Config;

namespace TestAutomationFramework.Core.Logging;

/// <summary>
/// Knows how the framework logs: to the console, to one log file per test run, and to the given sink
/// (used to attach each test's own log to the report). The caller owns the logger and must dispose it.
/// </summary>
public static class LoggerFactory
{
    private const string OutputTemplate = "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}";

    // One file per test run: the timestamp is taken once, when the first test starts
    private static readonly string RunTimestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

    public static Logger Create(Settings settings, TestLogSink testLog) =>
        new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console(outputTemplate: OutputTemplate)
            .WriteTo.File(Path.Combine(settings.Directories.Logs, $"log-{RunTimestamp}.txt"), outputTemplate: OutputTemplate, shared: true)
            .WriteTo.Sink(testLog)
            .CreateLogger();
}
