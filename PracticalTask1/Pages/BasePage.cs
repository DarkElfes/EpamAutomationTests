using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using PracticalTask1.Config;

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

    protected BasePage(IWebDriver driver)
    {
        Driver = driver;
        Wait = CreateWait(DefaultTimeout);
    }

    protected IWebDriver Driver { get; }

    protected WebDriverWait Wait { get; }

    /// <summary>A banner that must appear (first visit to epam.com). Fails if it never does.</summary>
    protected void AcceptCookiesBanner() => Click(AcceptCookiesButton);

    /// <summary>A banner that may or may not appear. Waits briefly and moves on if there is none.</summary>
    protected void AcceptCookiesIfShown()
    {
        try
        {
            CreateWait(CookieBannerTimeout).Until(d =>
            {
                d.FindElement(AcceptCookiesButton).Click();
                return true;
            });
        }
        catch (WebDriverTimeoutException)
        {
            // Banner not shown - nothing to accept
        }
    }

    protected IWebElement WaitVisible(By by) =>
        Wait.Until(d =>
        {
            var element = d.FindElement(by);
            return element.Displayed ? element : null;
        });

    protected void Click(By by) => Click(() => Driver.FindElement(by));

    protected void Click(Func<IWebElement> findElement) =>
        Wait.Until(_ =>
        {
            findElement().Click();
            return true;
        });

    /// <summary>Scrolls with the mouse wheel (Actions API) until the element is in the viewport.</summary>
    protected IWebElement ScrollTo(By by)
    {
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
