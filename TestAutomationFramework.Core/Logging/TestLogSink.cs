using System.Text;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Display;

namespace TestAutomationFramework.Core.Logging;

/// <summary>
/// Keeps the log lines of one test in memory, so they can be attached to that test in the Allure report.
/// The log file has the whole run; this has only the current test.
/// </summary>
public sealed class TestLogSink : ILogEventSink
{
    private readonly MessageTemplateTextFormatter _formatter =
        new("{Timestamp:HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}");

    private readonly StringWriter _text = new();
    private readonly Lock _sync = new();

    public void Emit(LogEvent logEvent)
    {
        lock (_sync)
        {
            _formatter.Format(logEvent, _text);
        }
    }

    public byte[] ToBytes()
    {
        lock (_sync)
        {
            return Encoding.UTF8.GetBytes(_text.ToString());
        }
    }
}
