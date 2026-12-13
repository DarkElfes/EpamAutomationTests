namespace TestAutomationFramework.Application.Pages;

/// <summary>An article opened from the Insights carousel. Articles live at different URLs, so the heading identifies the page.</summary>
public sealed class ArticlePage(WebDriverWrapper driver) : BasePage(driver)
{
    private static readonly By Heading = By.TagName("h1");

    /// <summary>The first non-empty heading on the page.</summary>
    public string Title =>
        Driver.WaitFor(
            () => Driver.GetTexts(Heading).Select(t => t.NormalizeSpaces()).FirstOrDefault(t => t.Length > 0),
            "article has a heading");

    protected override void WaitUntilLoaded()
    {
        Driver.WaitUntil(() => !Driver.Url.TrimEnd('/').EndsWith("/insights", StringComparison.OrdinalIgnoreCase), "the Insights list is left");
        _ = Title;
    }
}
