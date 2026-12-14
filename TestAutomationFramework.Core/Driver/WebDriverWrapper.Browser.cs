using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace TestAutomationFramework.Core.Driver;

/// <summary>Browser-level actions: start/close, navigation, waiting for conditions, scrolling, screenshots.</summary>
public sealed partial class WebDriverWrapper
{
    public BrowserType BrowserType => Settings.ActiveBrowser.Type;

    public string Url => Driver.Url;

    public string PageSource => Driver.PageSource;

    public void StartBrowser()
    {
        if (_driver is not null)
        {
            return;
        }

        Directory.CreateDirectory(Settings.Directories.Downloads);
        _driver = WebDriverFactory.Create(Settings.ActiveBrowser, Settings.Directories.Downloads);
        Logger.Information("Browser {Browser} ({Profile}) started", BrowserType, Settings.Browser);
    }

    public void Close()
    {
        if (_driver is null)
        {
            return;
        }

        try
        {
            _driver.Quit();
        }
        finally
        {
            _driver.Dispose();
            _driver = null;
            Logger.Information("Browser closed");
        }
    }

    public void NavigateTo(string url)
    {
        Logger.Information("Navigate to {Url}", url);
        Driver.Navigate().GoToUrl(url);
    }

    /// <summary>Waits until <paramref name="condition"/> is true. Throws <see cref="WebDriverTimeoutException"/> if it never is.</summary>
    public void WaitUntil(Func<bool> condition, string description)
    {
        Logger.Debug("Wait until {Condition}", description);
        CreateWait(Settings.Timeouts.Default).Until(_ => condition());
    }

    /// <summary>Waits until <paramref name="getValue"/> returns a value (not null) and returns it.</summary>
    public T WaitFor<T>(Func<T?> getValue, string description) where T : class
    {
        Logger.Debug("Wait for {Value}", description);
        return CreateWait(Settings.Timeouts.Default).Until(_ => getValue());
    }

    /// <summary>Like <see cref="WaitUntil"/>, but returns false instead of throwing when time runs out.</summary>
    public bool TryWaitUntil(Func<bool> condition, TimeSpan timeout, string description)
    {
        try
        {
            CreateWait(timeout).Until(_ => condition());
            return true;
        }
        catch (WebDriverTimeoutException)
        {
            // A timeout is the expected "no" here, not an error: its stack trace would only clutter the log
#pragma warning disable S6667
            Logger.Debug("Not {Condition} within {Seconds}s", description, timeout.TotalSeconds);
#pragma warning restore S6667
            return false;
        }
    }

    public bool UrlContains(string text) => Driver.Url.Contains(text, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Scrolls with the mouse wheel (Actions API) until the element is in the middle of the viewport.
    /// Scrolls by the element's distance from the viewport centre rather than with ScrollToElement:
    /// geckodriver rejects ScrollToElement for an element far below the screen (MoveTargetOutOfBoundsException).
    /// </summary>
    public void ScrollTo(By locator)
    {
        Logger.Information("Scroll to {Locator}", locator);
        Act(() =>
        {
            var distance = Convert.ToInt32(((IJavaScriptExecutor)Driver).ExecuteScript(
                "const r = arguments[0].getBoundingClientRect(); return Math.round(r.top + r.height / 2 - window.innerHeight / 2);",
                Find(locator)));
            new Actions(Driver).ScrollByAmount(0, distance).Perform();
        });
    }

    public byte[] TakeScreenshot() => ((ITakesScreenshot)Driver).GetScreenshot().AsByteArray;
}
