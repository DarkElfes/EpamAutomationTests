using OpenQA.Selenium;
using Serilog;
using TestAutomationFramework.Core.Config;
using TestAutomationFramework.Core.Driver;

namespace TestAutomationFramework.Core.Pages;

/// <summary>
/// Base for all page objects. A page describes what is on it (locators) and what a user can do there,
/// using the interactions below: every one of them waits explicitly for its element or condition
/// (timeouts from the configuration) and writes itself to the log. The work is done by <see cref="WebDriverWrapper"/>,
/// so pages and components share one implementation of waits, retries and logging.
/// The test passes the wrapper to the first page, and each page passes it on to the page it opens.
/// </summary>
public abstract class BasePage(WebDriverWrapper driver)
{
    /// <summary>Passed on to the next page or to a component; for interactions use the methods below.</summary>
    protected WebDriverWrapper Driver { get; } = driver;

    protected Settings Settings => Driver.Settings;

    protected ILogger Logger => Driver.Logger;

    protected string Url => Driver.Url;

    /// <summary>Waits until the browser is really on this page (e.g. by URL or a key element).</summary>
    protected abstract void WaitUntilLoaded();

    /// <summary>Waits until the page has opened, logs the navigation and returns the page.</summary>
    protected static T Loaded<T>(T page) where T : BasePage
    {
        page.WaitUntilLoaded();
        page.Logger.Information("Opened {Page} at {Url}", typeof(T).Name, page.Url);
        return page;
    }

    // Interactions

    protected void NavigateTo(string url) => Driver.NavigateTo(url);

    protected void Click(By locator) => Driver.Click(locator);

    protected void Type(By locator, string text) => Driver.Type(locator, text);

    protected void ScrollTo(By locator) => Driver.ScrollTo(locator);

    // Reading the page

    protected string GetText(By locator) => Driver.GetText(locator);

    protected IReadOnlyList<string> GetTexts(By locator) => Driver.GetTexts(locator);

    protected string GetProperty(By locator, string property) => Driver.GetProperty(locator, property);

    protected bool IsSelected(By locator) => Driver.IsSelected(locator);

    protected bool UrlContains(string text) => Driver.UrlContains(text);

    // Explicit waits

    protected void WaitVisible(By locator, string? description = null) => Driver.WaitVisible(locator, description);

    protected void WaitUntil(Func<bool> condition, string description) => Driver.WaitUntil(condition, description);

    protected void WaitUntilStill(By locator, string description) => Driver.WaitUntilStill(locator, description);

    protected T WaitFor<T>(Func<T?> getValue, string description) where T : class => Driver.WaitFor(getValue, description);

    protected bool TryWaitUntil(Func<bool> condition, TimeSpan timeout, string description) =>
        Driver.TryWaitUntil(condition, timeout, description);
}
