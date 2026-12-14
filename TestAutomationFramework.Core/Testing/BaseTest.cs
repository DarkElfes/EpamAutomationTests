using System.Runtime.CompilerServices;
using Allure.Net.Commons;
using Serilog;
using TestAutomationFramework.Core.Config;
using TestAutomationFramework.Core.Driver;
using TestAutomationFramework.Core.Logging;
using TestAutomationFramework.Core.Utils;
using TestAutomationFramework.Core.Validation;

namespace TestAutomationFramework.Core.Testing;

/// <summary>
/// Base for all test classes (xUnit + Allure).
/// xUnit creates a new instance of the test class for every test (and every data row), so each test gets
/// its own logger and browser from this constructor, and Dispose closes them after the test.
/// Test bodies run through <see cref="RunTest"/>: it logs start and result, and on failure saves a screenshot,
/// the page HTML and the URL and attaches them to the Allure report.
/// </summary>
public abstract class BaseTest : IDisposable
{
    private readonly TestLogSink _testLog = new();
    private readonly Serilog.Core.Logger _logger;

    protected BaseTest()
    {
        Settings = Configuration.Settings;
        _logger = LoggerFactory.Create(Settings, _testLog);
        Check = new Check(_logger);
        Driver = new WebDriverWrapper(Settings, _logger);

        try
        {
            Driver.StartBrowser();
        }
        // Logged for the run log and rethrown so xUnit fails the test: both are needed
#pragma warning disable S2139
        catch (Exception ex)
#pragma warning restore S2139
        {
            // Dispose is not called when the constructor throws, so release the log file here
            _logger.Error(ex, "Browser {Browser} could not be started", Settings.Browser);
            _logger.Dispose();
            throw;
        }
    }

    protected Settings Settings { get; }

    protected ILogger Logger => _logger;

    protected WebDriverWrapper Driver { get; }

    /// <summary>Validation: assertions that are logged and shown as steps in the report.</summary>
    protected Check Check { get; }

    /// <summary>
    /// Runs the test body. <paramref name="testCase"/> describes the data row (shown in the log and diagnostics file names);
    /// <paramref name="testName"/> is filled in by the compiler with the calling test method's name.
    /// </summary>
    protected void RunTest(string testCase, Action test, [CallerMemberName] string testName = "")
    {
        Logger.Information("===== START {TestName} [{TestCase}] on {Browser} =====", testName, testCase, Driver.BrowserType);
        try
        {
            test();
            Logger.Information("===== PASSED {TestName} [{TestCase}] =====", testName, testCase);
        }
        // Logged with diagnostics and rethrown so xUnit fails the test: both are needed
#pragma warning disable S2139
        catch (Exception ex)
#pragma warning restore S2139
        {
            var files = Diagnostics.Save(Driver, $"{testName}_{testCase}");
            Logger.Error(ex, "===== FAILED {TestName} [{TestCase}] at {Url}. Diagnostics saved to {Directory} =====",
                testName, testCase, SafeUrl(), Settings.Directories.Diagnostics);
            AttachFiles(files);
            WarnIfBotCheck();
            throw;
        }
        finally
        {
            AllureApi.AddAttachment("Test log", "text/plain", _testLog.ToBytes(), ".txt");
        }
    }

    /// <summary>xUnit calls this after every test.</summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        try
        {
            Driver.Close();
        }
        finally
        {
            // Release the log file even if closing the browser failed, otherwise the next test can't write to it
            _logger.Dispose();
        }
    }

    /// <summary>
    /// The site's bot protection (Cloudflare) can replace any page, which makes a test fail on a timeout or a wrong text.
    /// Says so in the log, so such a failure is not taken for a bug in the test.
    /// </summary>
    private void WarnIfBotCheck()
    {
        try
        {
            var page = Driver.PageSource;
            // Texts of the check page itself (a real page can load Cloudflare scripts too, e.g. for a form captcha)
            if (page.Contains("Performing security verification", StringComparison.OrdinalIgnoreCase)
                || page.Contains("Verify you are human", StringComparison.OrdinalIgnoreCase))
            {
                Logger.Warning("The page is a Cloudflare bot check, not the site: the browser was blocked. Wait a few minutes and run again.");
            }
        }
        catch (Exception ex) when (ex is OpenQA.Selenium.WebDriverException or InvalidOperationException)
        {
            // Best-effort hint only: never hide the original failure
        }
    }

    private string SafeUrl()
    {
        try
        {
            return Driver.Url;
        }
        catch (Exception ex) when (ex is OpenQA.Selenium.WebDriverException or InvalidOperationException)
        {
            return "<unknown>";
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
}
