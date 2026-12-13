using TestAutomationFramework.Application.Components;

namespace TestAutomationFramework.Application.Pages;

/// <summary>epam.com/careers.</summary>
public sealed class CareersPage(WebDriverWrapper driver) : BasePage(driver)
{
    private const string UrlPart = "/careers";

    // CSS shows the button text in uppercase, and Selenium matches the rendered text
    private static readonly By StartSearchButton = By.PartialLinkText("START YOUR SEARCH");

    /// <summary>Opens careers.epam.com/en/jobs (a separate site with its own cookie banner).</summary>
    [AllureStep("Click 'Start your search here'")]
    public JobSearchPage StartSearch()
    {
        Driver.Click(StartSearchButton);
        new CookieBanner(Driver).AcceptIfShown();
        return Loaded(new JobSearchPage(Driver));
    }

    /// <summary>The URL alone is not enough: a bot check (Cloudflare) is shown at the same URL.</summary>
    protected override void WaitUntilLoaded()
    {
        Driver.WaitUntil(() => Driver.UrlContains(UrlPart), "Careers page URL is open");
        Driver.WaitVisible(StartSearchButton, "'Start your search' button is visible");
    }
}
