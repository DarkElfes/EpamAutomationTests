namespace PracticalTask1.Pages;

public sealed class CareersPage(
    IWebDriver driver,
    ILogger logger
    ) : BasePage(driver, logger)
{
    private static readonly By StartSearchButton = By.PartialLinkText("START YOUR SEARCH");

    /// <summary>Opens careers.epam.com/en/jobs (a separate site with its own cookie banner).</summary>
    [AllureStep("Click 'Start your search here'")]
    public JobSearchPage StartSearch()
    {
        Click(StartSearchButton);
        AcceptCookiesIfShown();
        return Loaded(new JobSearchPage(Driver, Logger));
    }

    protected override void WaitUntilLoaded()
        => Wait.Until(d => d.Url.Contains("/careers", StringComparison.OrdinalIgnoreCase));
}
