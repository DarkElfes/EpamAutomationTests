namespace TestAutomationFramework.Application.Pages;

/// <summary>careers.epam.com/en/vacancy/...</summary>
public sealed class VacancyPage(WebDriverWrapper driver) : BasePage(driver)
{
    private const string UrlPart = "/vacancy";

    private static readonly By PageBody = By.TagName("body");

    /// <summary>Waits until the page text contains <paramref name="text"/>. Returns false if it doesn't within the default timeout.</summary>
    public bool WaitForText(string text) =>
        Driver.TryWaitUntil(
            () => Driver.GetText(PageBody).Contains(text, StringComparison.OrdinalIgnoreCase),
            Driver.Settings.Timeouts.Default,
            $"vacancy page mentions '{text}'");

    protected override void WaitUntilLoaded() =>
        Driver.WaitUntil(() => Driver.UrlContains(UrlPart), "vacancy page is open");
}
