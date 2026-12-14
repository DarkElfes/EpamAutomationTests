using OpenQA.Selenium;

namespace TestAutomationFramework.Core.Driver;

/// <summary>
/// Actions on elements. Every action finds its element again inside a wait, so an element the page
/// re-rendered (stale) is simply found again. Pages pass locators and never hold IWebElement themselves.
/// </summary>
public sealed partial class WebDriverWrapper
{
    /// <summary>
    /// Brings the element to the middle of the viewport, then clicks it. Browsers differ in how they scroll
    /// an element into view before a click (geckodriver gives up on some elements Chrome reaches), so the wrapper does it itself.
    /// </summary>
    public void Click(By locator)
    {
        Logger.Information("Click {Locator}", locator);
        Act(() =>
        {
            var element = Find(locator);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].scrollIntoView({block: 'center', inline: 'nearest'});", element);
            element.Click();
        });
    }

    /// <summary>Waits until the element stops moving (e.g. a slide animation has finished), so a click lands where it should.</summary>
    public void WaitUntilStill(By locator, string description)
    {
        Logger.Debug("Wait until {Element} stops moving", description);
        System.Drawing.Point? last = null;
        CreateWait(Settings.Timeouts.Default).Until(_ =>
        {
            var current = Find(locator).Location;
            var still = current == last;
            last = current;
            return still;
        });
    }

    /// <summary>Clicks if the element shows up within the optional-element timeout, otherwise moves on.</summary>
    public void ClickIfShown(By locator)
    {
        Logger.Information("Click {Locator} if shown (wait up to {Seconds}s)", locator, Settings.Timeouts.OptionalElementSeconds);
        try
        {
            CreateWait(Settings.Timeouts.OptionalElement).Until(_ =>
            {
                Find(locator).Click();
                return true;
            });
        }
        catch (WebDriverTimeoutException)
        {
            // A timeout means the element is not there, which is allowed: no stack trace in the log
#pragma warning disable S6667
            Logger.Information("{Locator} not shown", locator);
#pragma warning restore S6667
        }
    }

    public void Type(By locator, string text)
    {
        Logger.Information("Type '{Text}' into {Locator}", text, locator);
        Act(() =>
        {
            var input = Find(locator);
            input.Clear();
            input.SendKeys(text);
        });
    }

    public string GetText(By locator)
    {
        var text = Read(() => Find(locator).Text);
        Logger.Debug("Text of {Locator}: '{Text}'", locator, text);
        return text;
    }

    /// <summary>Texts of all elements found by the locator (an empty list if there are none).</summary>
    public IReadOnlyList<string> GetTexts(By locator) =>
        Read(() => Driver.FindElements(locator).Select(e => e.Text).ToList());

    public string GetProperty(By locator, string property) =>
        Read(() => Find(locator).GetDomProperty(property) ?? string.Empty);

    public bool IsSelected(By locator)
    {
        var selected = Read(() => Find(locator).Selected);
        Logger.Debug("{Locator} selected: {Selected}", locator, selected);
        return selected;
    }

    public void WaitVisible(By locator, string? description = null) =>
        WaitFor(() => Driver.FindElements(locator).FirstOrDefault(e => e.Displayed), description ?? $"{locator} is visible");

    private IWebElement Find(By locator) => Driver.FindElement(locator);

    /// <summary>Runs an action until it succeeds; "not there yet" errors are retried until the default timeout.</summary>
    private void Act(Action action) =>
        CreateWait(Settings.Timeouts.Default).Until(_ =>
        {
            action();
            return true;
        });

    /// <summary>Reads a value, retrying while the element is missing or being re-rendered.</summary>
    private T Read<T>(Func<T> read)
    {
        T value = default!;
        Act(() => value = read());
        return value;
    }
}
