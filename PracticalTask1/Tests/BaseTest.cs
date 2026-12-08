using System.Runtime.CompilerServices;
using Allure.Net.Commons;
using PracticalTask1.Utils;

namespace PracticalTask1.Tests;

/// <summary>
/// xUnit creates a new instance of the test class for every test (and every data row), so each test gets its own
/// browser from this constructor. Dispose closes the browser after the test.
/// The test passes Driver into the first page object, and each page passes it on to the page it opens.
/// </summary>
public abstract class BaseTest : IDisposable
{
    private bool _disposed;

    private static readonly string RunLogFile =
        Path.Combine(ConfigReader.LogsDirectory, $"log-{DateTime.Now:yyyyMMdd_HHmmss}.txt");

    // This test's log lines only, for the Allure report
    private readonly TestLogSink _testLog = new();

    protected BaseTest()
    {
        DownloadDirectory = ConfigReader.DownloadsDirectory;
        Directory.CreateDirectory(DownloadDirectory);
        Driver = DriverFactory.Create(ConfigReader.GetActiveBrowser(), DownloadDirectory);
        Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console()
            .WriteTo.File(RunLogFile)
            .WriteTo.Sink(_testLog)
            .CreateLogger();

        Logger.Debug("Browser {BrowserType} started", ConfigReader.Browser);
    }

    protected IWebDriver Driver { get; }

    protected string DownloadDirectory { get; }

    protected ILogger Logger { get; }

    /// <summary>
    /// Runs the test body: logs its start and result, and on failure saves HTML, a screenshot and the URL
    /// and attaches them to the Allure report, then rethrows. The test's log is attached either way.
    /// <paramref name="testName"/> is filled in by the compiler with the calling test method's name.
    /// </summary>
    protected void RunWithDiagnostics(string testCase, Action test, [CallerMemberName] string testName = "")
    {
        Logger.Information("===== START {TestName} [{TestCase}] =====", testName, testCase);
        try
        {
            test();
            Logger.Information("===== PASSED {TestName} [{TestCase}] =====", testName, testCase);
        }
        catch (Exception ex)
        {
            var files = Diagnostics.Save(Driver, testCase);
            Logger.Error(ex, "===== FAILED {TestName} [{TestCase}] at {Url}. Diagnostics saved to {Directory} =====",
                testName, testCase, Driver.Url, ConfigReader.DiagnosticsDirectory);
            AttachFiles(files);
            throw;
        }
        finally
        {
            AllureApi.AddAttachment("Test log", "text/plain", _testLog.ToBytes(), ".txt");
        }
    }

    /// <summary>Runs an assertion as a step in the Allure report and logs whether it passed or failed.</summary>
    protected void Verify(string description, Action assertion)
    {
        try
        {
            AllureApi.Step($"Verify: {description}", assertion);
            Logger.Information("Assert PASSED: {Description}", description);
        }
        catch (Exception ex)
        {
            Logger.Error("Assert FAILED: {Description}. {Message}", description, ex.Message);
            throw;
        }
    }

    private static void AttachFiles(IEnumerable<string> files)
    {
        foreach (var file in files)
        {
            var (name, type) = Path.GetExtension(file) switch
            {
                ".png" => ("Screenshot", "image/png"),
                ".html" => ("Page HTML", "text/html"),
                _ => ("Page URL", "text/plain")
            };
            AllureApi.AddAttachment(name, type, File.ReadAllBytes(file), Path.GetExtension(file));
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            Driver.Quit();
            Driver.Dispose();
            Logger.Debug("Browser closed");
            // Release the log file, otherwise the next test's logger can't open it
            (Logger as IDisposable)?.Dispose();
            // Downloaded files are kept so they can be checked after the run
        }

        _disposed = true;
    }
}
