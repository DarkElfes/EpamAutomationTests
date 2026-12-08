global using Allure.Net.Commons.Attributes;
global using Serilog;
global using OpenQA.Selenium;
global using PracticalTask1.Config;
// Allure.Xunit brings in Xunit.ConfigReader, which clashes with ours through the global "using Xunit"
global using ConfigReader = PracticalTask1.Config.ConfigReader;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace PracticalTask1.Pages;

/// <summary>
/// Shared waits, clicks and scrolling for all pages.
/// The test passes the driver in, and each page hands it to the next one, so all pages work with the same browser.
/// </summary>
public abstract class BasePage
{
    protected static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(ConfigReader.TimeoutSeconds);
    private static readonly TimeSpan CookieBannerTimeout = TimeSpan.FromSeconds(5);

    // Same cookie banner (OneTrust) on epam.com and careers.epam.com
    private static readonly By AcceptCookiesButton = By.Id("onetrust-accept-btn-handler");

    protected BasePage(IWebDriver driver, ILogger logger)
    {
        Driver = driver;
        Logger = logger;
        Wait = CreateWait(DefaultTimeout);
    }

    protected IWebDriver Driver { get; }
    protected ILogger Logger { get; }
    protected WebDriverWait Wait { get; }

    protected abstract void WaitUntilLoaded();

    /// <summary>Waits until the page has opened and logs the navigation, then returns the page.</summary>
    protected static T Loaded<T>(T page) where T : BasePage
    {
        page.WaitUntilLoaded();
        page.Logger.Information("Opened {Page} at {Url}", typeof(T).Name, page.Driver.Url);
        return page;
    }

    protected void NavigateTo(string url)
    {
        Logger.Information("Navigate to {Url}", url);
        Driver.Navigate().GoToUrl(url);
    }

    /// <summary>A banner that must appear (first visit to epam.com). Fails if it never does.</summary>
    protected void AcceptCookiesBanner()
    {
        Click(AcceptCookiesButton);
        Logger.Information("Cookie banner accepted");
    }

    /// <summary>A banner that may or may not appear. Waits briefly and moves on if there is none.</summary>
    protected void AcceptCookiesIfShown()
    {
        try
        {
            Logger.Information("Waiting for cookie banner to appear (timeout {TimeoutSeconds}s)", CookieBannerTimeout.TotalSeconds);
            CreateWait(CookieBannerTimeout).Until(d =>
            {
                d.FindElement(AcceptCookiesButton).Click();
                return true;
            });
            Logger.Information("Cookie banner accepted");
        }
        catch (WebDriverTimeoutException)
        {
            Logger.Information("Cookie banner not shown (timeout {TimeoutSeconds}s)", CookieBannerTimeout.TotalSeconds);
            // Banner not shown - nothing to accept
        }
    }

    protected IWebElement WaitVisible(By by)
    {
        Logger.Debug("Wait until visible: {Locator}", by);
        return Wait.Until(d =>
        {
            var element = d.FindElement(by);
            return element.Displayed ? element : null;
        });
    }

    protected void Click(By by) => Click(by.ToString(), () => Driver.FindElement(by));

    /// <summary>Clicks an element found relative to another one. <paramref name="description"/> is what goes to the log.</summary>
    protected void Click(string description, Func<IWebElement> findElement)
    {
        Logger.Information("Click {Element}", description);
        Wait.Until(_ =>
        {
            findElement().Click();
            return true;
        });
    }

    protected void Type(By by, string text)
    {
        Logger.Information("Type '{Text}' into {Locator}", text, by);
        // Inside the wait, so a re-rendered (stale) field is found again and the text retyped
        Wait.Until(d =>
        {
            var input = d.FindElement(by);
            input.Clear();
            input.SendKeys(text);
            return true;
        });
    }

    /// <summary>Scrolls with the mouse wheel (Actions API) until the element is in the viewport.</summary>
    protected IWebElement ScrollTo(By by)
    {
        Logger.Information("Scroll to {Locator}", by);
        var element = Wait.Until(d => d.FindElement(by));
        new Actions(Driver).ScrollToElement(element).Perform();
        return element;
    }

    protected bool WaitFor(Func<bool> condition, TimeSpan timeout)
    {
        try
        {
            return CreateWait(timeout).Until(_ => condition());
        }
        catch (WebDriverTimeoutException)
        {
            Logger.Debug("Condition not met within {TimeoutSeconds}s", timeout.TotalSeconds);
            return false;
        }
    }

    protected static string NormalizeSpaces(string text) =>
        string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    /// <summary>Every wait ignores the same exceptions, whatever its timeout.</summary>
    private WebDriverWait CreateWait(TimeSpan timeout)
    {
        var wait = new WebDriverWait(Driver, timeout);
        wait.IgnoreExceptionTypes(
            typeof(NoSuchElementException),
            typeof(StaleElementReferenceException),
            typeof(ElementNotInteractableException));
        return wait;
    }
}
