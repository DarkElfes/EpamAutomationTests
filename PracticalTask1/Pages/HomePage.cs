using OpenQA.Selenium;
using PracticalTask1.Config;

namespace PracticalTask1.Pages;

public sealed class HomePage(
    IWebDriver driver
    ) : BasePage(driver)
{
    private static readonly By CareersLink = By.LinkText("Careers");
    private static readonly By InsightsLink = By.XPath("//a[contains(@class,'top-navigation__item-link') and normalize-space()='Insights']");
    private static readonly By Footer = By.TagName("footer");

    // CSS uppercases the footer link text, so match the DOM text with XPath instead of LinkText
    private static By FooterLink(string text) => By.XPath($"//footer//a[normalize-space()='{text}']");

    public HomePage Open()
    {
        Driver.Navigate().GoToUrl(ConfigReader.BaseUrl);
        return this;
    }

    public HomePage AcceptCookies()
    {
        AcceptCookiesBanner();
        return this;
    }

    public CareersPage GoToCareers()
    {
        Click(CareersLink);
        return new CareersPage(Driver);
    }

    public InsightsPage GoToInsights()
    {
        Click(InsightsLink);
        return new InsightsPage(Driver);
    }

    public HomePage ScrollToFooter()
    {
        ScrollTo(Footer);
        return this;
    }

    public HomePage ClickFooterLink(string text)
    {
        Click(FooterLink(text));
        return this;
    }
}
