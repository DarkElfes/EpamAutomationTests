using OpenQA.Selenium;

namespace PracticalTask1.Pages;

public sealed class ArticlePage : BasePage
{
    private static readonly By Heading = By.TagName("h1");

    public ArticlePage(IWebDriver driver) : base(driver)
    {
        Wait.Until(d => !d.Url.TrimEnd('/').EndsWith("/insights", StringComparison.OrdinalIgnoreCase));
    }

    public string Title =>
        Wait.Until(d => d.FindElements(Heading)
            .Select(h => NormalizeSpaces(h.Text))
            .FirstOrDefault(t => t.Length > 0));
}
