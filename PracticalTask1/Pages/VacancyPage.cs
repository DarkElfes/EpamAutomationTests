namespace PracticalTask1.Pages;

public sealed class VacancyPage(
    IWebDriver driver,
    ILogger logger
    ) : BasePage(driver, logger)
{
    private static readonly By PageBody = By.TagName("body");    // TagName

    public string BodyText => Driver.FindElement(PageBody).Text;

    public bool WaitForText(string text) =>
        WaitFor(() => BodyText.Contains(text, StringComparison.OrdinalIgnoreCase), TimeSpan.FromSeconds(ConfigReader.TimeoutSeconds));

    protected override void WaitUntilLoaded()
        => Wait.Until(d => d.Url.Contains("/vacancy", StringComparison.OrdinalIgnoreCase));
}
