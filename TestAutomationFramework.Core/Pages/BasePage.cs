using TestAutomationFramework.Core.Driver;

namespace TestAutomationFramework.Core.Pages;

/// <summary>
/// Base for all page objects. A page describes what is on it (locators) and what a user can do there;
/// how to click, type and wait is the job of <see cref="WebDriverWrapper"/>.
/// The test passes the wrapper to the first page, and each page passes it on to the page it opens.
/// </summary>
public abstract class BasePage(WebDriverWrapper driver)
{
    protected WebDriverWrapper Driver { get; } = driver;

    /// <summary>Waits until the browser is really on this page (e.g. by URL or a key element).</summary>
    protected abstract void WaitUntilLoaded();

    /// <summary>Waits until the page has opened, logs the navigation and returns the page.</summary>
    protected static T Loaded<T>(T page) where T : BasePage
    {
        page.WaitUntilLoaded();
        page.Driver.Logger.Information("Opened {Page} at {Url}", typeof(T).Name, page.Driver.Url);
        return page;
    }
}
