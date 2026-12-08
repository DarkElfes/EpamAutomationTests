using OpenQA.Selenium;
using PracticalTask1.Config;
using Serilog;

namespace PracticalTask1.Pages;

public sealed class HomePage(
    IWebDriver driver,
    ILogger logger
    ) : BasePage(driver, logger)
{
    private static readonly By CareersLink = By.LinkText("Careers");
    private static readonly By InsightsLink = By.XPath("//a[contains(@class,'top-navigation__item-link') and normalize-space()='Insights']");
    private static readonly By Footer = By.TagName("footer");

    // CSS uppercases the footer link text, so match the DOM text with XPath instead of LinkText
    private static By FooterLink(string text) => By.XPath($"//footer//a[normalize-space()='{text}']");

    [AllureStep("Open the home page")]
    public HomePage Open()
    {
        NavigateTo(ConfigReader.BaseUrl);
        return Loaded(this);
    }

    [AllureStep("Accept cookies")]
    public HomePage AcceptCookies()
    {
        AcceptCookiesBanner();
        return this;
    }

    [AllureStep("Go to Careers")]
    public CareersPage GoToCareers()
    {
        Click(CareersLink);
        return Loaded(new CareersPage(Driver, Logger));
    }

    [AllureStep("Go to Insights")]
    public InsightsPage GoToInsights()
    {
        Click(InsightsLink);
        return Loaded(new InsightsPage(Driver, Logger));
    }

    [AllureStep("Scroll down to the footer")]
    public HomePage ScrollToFooter()
    {
        ScrollTo(Footer);
        return this;
    }

    [AllureStep("Click footer link {text}")]
    public HomePage ClickFooterLink(string text)
    {
        Click(FooterLink(text));
        return this;
    }

    protected override void WaitUntilLoaded()
        => Wait.Until(d => d.Url.StartsWith(ConfigReader.BaseUrl, StringComparison.OrdinalIgnoreCase));
}
