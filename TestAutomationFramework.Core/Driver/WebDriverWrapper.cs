using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Serilog;
using TestAutomationFramework.Core.Config;

namespace TestAutomationFramework.Core.Driver;

/// <summary>
/// The only way pages and tests talk to the browser. Every action waits for its element,
/// retries if the page re-renders it, and writes itself to the log.
/// Split into parts: this file holds the shared state,
/// <c>WebDriverWrapper.Browser.cs</c> - browser-level actions (navigation, waits, scrolling, screenshots),
/// <c>WebDriverWrapper.Elements.cs</c> - actions on elements (click, type, read).
/// </summary>
public sealed partial class WebDriverWrapper(Settings settings, ILogger logger) : IDisposable
{
    private IWebDriver? _driver;

    public Settings Settings { get; } = settings;

    public ILogger Logger { get; } = logger;

    private IWebDriver Driver =>
        _driver ?? throw new InvalidOperationException("The browser is not started. Call StartBrowser() first.");

    public void Dispose() => Close();

    /// <summary>A wait that ignores the usual "not there yet" errors, so the condition is simply tried again.</summary>
    private WebDriverWait CreateWait(TimeSpan timeout)
    {
        var wait = new WebDriverWait(Driver, timeout) { PollingInterval = Settings.Timeouts.Polling };
        wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException),
            typeof(ElementNotInteractableException),
            typeof(ElementClickInterceptedException));
        return wait;
    }
}
