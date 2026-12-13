using TestAutomationFramework.Application.Components;

namespace TestAutomationFramework.Application.Pages;

/// <summary>epam.com home page.</summary>
public sealed class HomePage(WebDriverWrapper driver) : BasePage(driver)
{
    private static readonly By TopNavigation = By.CssSelector(".top-navigation__item-link");
    private static readonly By CareersLink = By.LinkText("Careers");
    private static readonly By InsightsLink = By.XPath("//a[contains(@class,'top-navigation__item-link') and normalize-space()='Insights']");
    private static readonly By Footer = By.TagName("footer");

    // CSS uppercases the footer link text, so match the DOM text with XPath instead of LinkText
    private static By FooterLink(string text) => By.XPath($"//footer//a[normalize-space()='{text}']");

    [AllureStep("Open the home page")]
    public HomePage Open()
    {
        Driver.NavigateTo(Driver.Settings.BaseUrl);
        return Loaded(this);
    }

    [AllureStep("Accept cookies")]
    public HomePage AcceptCookies()
    {
        new CookieBanner(Driver).Accept();
        return this;
    }

    [AllureStep("Go to Careers")]
    public CareersPage GoToCareers()
    {
        Driver.Click(CareersLink);
        return Loaded(new CareersPage(Driver));
    }

    [AllureStep("Go to Insights")]
    public InsightsPage GoToInsights()
    {
        Driver.Click(InsightsLink);
        return Loaded(new InsightsPage(Driver));
    }

    [AllureStep("Scroll down to the footer")]
    public HomePage ScrollToFooter()
    {
        Driver.ScrollTo(Footer);
        return this;
    }

    [AllureStep("Click footer link {text}")]
    public HomePage ClickFooterLink(string text)
    {
        Driver.Click(FooterLink(text));
        return this;
    }

    /// <summary>
    /// The URL alone is not enough: a bot check (Cloudflare) is shown at the same URL.
    /// The top menu is there only on the real page.
    /// </summary>
    protected override void WaitUntilLoaded()
    {
        Driver.WaitUntil(() => Driver.Url.StartsWith(Driver.Settings.BaseUrl, StringComparison.OrdinalIgnoreCase), "home page URL is open");
        Driver.WaitVisible(TopNavigation, "home page top menu is visible");
    }
}
