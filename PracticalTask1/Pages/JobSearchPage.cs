namespace PracticalTask1.Pages;

public sealed class JobSearchPage(
    IWebDriver driver,
    ILogger logger
    ) : BasePage(driver, logger)
{
    private const string RemoteFilterInUrl = "vacancy_type=remote";
    private static readonly TimeSpan FilterApplyTimeout = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan SearchApplyTimeout = TimeSpan.FromSeconds(3);

    private static readonly By SearchForm = By.CssSelector("form[aria-label='form']");
    private static readonly By LocationField = By.ClassName("dropdown__input");
    private static readonly By KeywordInput = By.Name("search");
    private static readonly By RemoteCheckbox = By.Name("vacancy_type-Remote");
    private static readonly By RemoteCheckboxLabel = By.XPath("//input[@name='vacancy_type-Remote']/following-sibling::label");
    private static readonly By SearchButton = By.XPath("//button[@name='submit_search_box_button']");
    private static readonly By ResultCards = By.CssSelector("div[class^='List_list'] > div");
    private static readonly By LastResultCard = By.CssSelector("div[class^='List_list'] > div:last-child");
    private static readonly By CardTitleLink = By.XPath(".//a[@data-testid='job-card-link']");

    private string _keyword = string.Empty;

    public bool IsRemoteSelected => Driver.FindElement(RemoteCheckbox).Selected;

    private static By LocationOption(string location) => By.XPath($"//div[contains(@class,'dropdown__option') and normalize-space(.)='{location}']");

    [AllureStep("Select location {location}")]
    public JobSearchPage SelectLocation(string location)
    {
        Logger.Information("Select location '{Location}'", location);
        var form = WaitVisible(SearchForm);
        Click("Location dropdown", () => form.FindElement(LocationField));
        Click(LocationOption(location));
        return this;
    }

    [AllureStep("Enter keyword {keyword}")]
    public JobSearchPage EnterKeyword(string keyword)
    {
        _keyword = keyword;
        TypeKeyword();
        return this;
    }

    /// <summary>
    /// The form can re-render after loading and clear the typed keyword,
    /// so the keyword is re-typed and Search clicked again until the search shows up in the URL.
    /// </summary>
    [AllureStep("Click Search")]
    public JobSearchPage Search()
    {
        Logger.Information("Search for '{Keyword}'", _keyword);
        Wait.Until(_ =>
        {
            if (IsKeywordSearched())
            {
                return true;
            }

            if (!string.Equals(WaitVisible(KeywordInput).GetDomProperty("value"), _keyword, StringComparison.Ordinal))
            {
                Logger.Warning("Keyword field was cleared by the page, typing it again");
                TypeKeyword();
            }

            Click(SearchButton);
            return WaitFor(IsKeywordSearched, SearchApplyTimeout);
        });
        return this;
    }

    private void TypeKeyword() => Type(KeywordInput, _keyword);

    private bool IsKeywordSearched() =>
        Driver.Url.Contains($"search={_keyword}", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// The list re-renders right after a search and can swallow an early click,
    /// so the click is retried until the filter appears in the URL.
    /// </summary>
    [AllureStep("Select the 'Remote' filter")]
    public JobSearchPage SelectRemote()
    {
        Logger.Information("Select the 'Remote' filter");
        Wait.Until(_ =>
        {
            if (IsRemoteFilterApplied())
            {
                return true;
            }

            Click(RemoteCheckboxLabel);
            return WaitFor(IsRemoteFilterApplied, FilterApplyTimeout);
        });
        return this;
    }

    [AllureStep("Open the last result")]
    public VacancyPage OpenLastResult()
    {
        Wait.Until(d => d.FindElements(ResultCards).Count > 0);
        var lastCard = WaitVisible(LastResultCard);
        Logger.Information("Open the last of {Count} results: '{Title}'", Driver.FindElements(ResultCards).Count, lastCard.FindElement(CardTitleLink).Text);
        Click("Last result title link", () => lastCard.FindElement(CardTitleLink));
        return Loaded(new VacancyPage(Driver, Logger));
    }

    private bool IsRemoteFilterApplied() =>
        Driver.Url.Contains(RemoteFilterInUrl, StringComparison.OrdinalIgnoreCase);

    protected override void WaitUntilLoaded()
        => Wait.Until(d => d.Url.Contains("/jobs", StringComparison.OrdinalIgnoreCase));
}
