namespace PracticalTask1.Pages;

public sealed class ArticlePage(
    IWebDriver driver,
    ILogger logger
    ) : BasePage(driver, logger)
{
    private static readonly By Heading = By.TagName("h1");

    public string Title =>
        Wait.Until(d => d.FindElements(Heading)
            .Select(h => NormalizeSpaces(h.Text))
            .FirstOrDefault(t => t.Length > 0));

    protected override void WaitUntilLoaded()
        => Wait.Until(d => !d.Url.TrimEnd('/').EndsWith("/insights", StringComparison.OrdinalIgnoreCase));
}
