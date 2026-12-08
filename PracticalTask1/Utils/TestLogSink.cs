using System.Text;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting.Display;

namespace PracticalTask1.Utils;

/// <summary>
/// Keeps the log lines of one test in memory, so they can be attached to that test in the Allure report.
/// The log file has the whole run; this has only the current test.
/// </summary>
public sealed class TestLogSink : ILogEventSink
{
    private readonly MessageTemplateTextFormatter _formatter =
        new("{Timestamp:HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}");

    private readonly StringWriter _text = new();

    public void Emit(LogEvent logEvent)
    {
        lock (_text)
        {
            _formatter.Format(logEvent, _text);
        }
    }

    public byte[] ToBytes()
    {
        lock (_text)
        {
            return Encoding.UTF8.GetBytes(_text.ToString());
        }
    }
}
