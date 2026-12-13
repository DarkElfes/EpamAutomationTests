namespace TestAutomationFramework.Application.Pages;

/// <summary>careers.epam.com/en/jobs: the search form, filters and results.</summary>
public sealed class JobSearchPage(WebDriverWrapper driver) : BasePage(driver)
{
    private const string UrlPart = "/jobs";
    private const string RemoteFilterInUrl = "vacancy_type=remote";

    // The first dropdown on the page is the Location field of the search form
    private static readonly By LocationField = By.ClassName("dropdown__input");
    private static readonly By KeywordInput = By.Name("search");
    private static readonly By RemoteCheckbox = By.Name("vacancy_type-Remote");
    private static readonly By RemoteCheckboxLabel = By.XPath("//input[@name='vacancy_type-Remote']/following-sibling::label");
    private static readonly By SearchButton = By.XPath("//button[@name='submit_search_box_button']");
    private static readonly By LastResultTitleLink = By.CssSelector("div[class^='List_list'] > div:last-child a[data-testid='job-card-link']");

    private string _keyword = string.Empty;

    private static By LocationOption(string location) =>
        By.XPath($"//div[contains(@class,'dropdown__option') and normalize-space(.)='{location}']");

    public bool IsRemoteSelected => Driver.IsSelected(RemoteCheckbox);

    [AllureStep("Select location {location}")]
    public JobSearchPage SelectLocation(string location)
    {
        Driver.Click(LocationField);
        Driver.Click(LocationOption(location));
        return this;
    }

    [AllureStep("Enter keyword {keyword}")]
    public JobSearchPage EnterKeyword(string keyword)
    {
        _keyword = keyword;
        Driver.Type(KeywordInput, keyword);
        return this;
    }

    /// <summary>
    /// The form can re-render after loading and clear the typed keyword,
    /// so the keyword is typed again and Search clicked again until the search shows up in the URL.
    /// </summary>
    [AllureStep("Click Search")]
    public JobSearchPage Search()
    {
        Driver.WaitUntil(() =>
        {
            if (IsKeywordSearched())
            {
                return true;
            }

            if (!string.Equals(Driver.GetProperty(KeywordInput, "value"), _keyword, StringComparison.Ordinal))
            {
                Driver.Logger.Warning("Keyword field was cleared by the page, typing it again");
                Driver.Type(KeywordInput, _keyword);
            }

            Driver.Click(SearchButton);
            return Driver.TryWaitUntil(IsKeywordSearched, Driver.Settings.Timeouts.RetryAttempt, "search is in the URL");
        }, $"search for '{_keyword}' is applied");
        return this;
    }

    /// <summary>
    /// The list re-renders right after a search and can swallow an early click,
    /// so the click is retried until the filter appears in the URL.
    /// The label toggles the checkbox, so it is clicked only while the box is unchecked:
    /// a second click after a slow URL update would turn the filter off again.
    /// </summary>
    [AllureStep("Select the 'Remote' filter")]
    public JobSearchPage SelectRemote()
    {
        Driver.WaitUntil(() =>
        {
            if (IsRemoteFilterApplied())
            {
                return true;
            }

            if (!IsRemoteSelected)
            {
                Driver.Click(RemoteCheckboxLabel);
            }

            return Driver.TryWaitUntil(IsRemoteFilterApplied, Driver.Settings.Timeouts.RetryAttempt, "Remote filter is in the URL");
        }, "'Remote' filter is applied");
        return this;
    }

    [AllureStep("Open the last result")]
    public VacancyPage OpenLastResult()
    {
        Driver.WaitVisible(LastResultTitleLink, "search results are shown");
        Driver.Logger.Information("Open the last result: '{Title}'", Driver.GetText(LastResultTitleLink));
        Driver.Click(LastResultTitleLink);
        return Loaded(new VacancyPage(Driver));
    }

    /// <summary>The URL has the keyword URL-encoded (C# → C%23), and "search=Java" must not match "search=JavaScript".</summary>
    private bool IsKeywordSearched()
    {
        var query = new Uri(Driver.Url).Query.TrimStart('?').Split('&');
        return query.Any(p => p.StartsWith("search=", StringComparison.Ordinal)
            && string.Equals(Uri.UnescapeDataString(p["search=".Length..].Replace('+', ' ')), _keyword, StringComparison.OrdinalIgnoreCase));
    }

    private bool IsRemoteFilterApplied() => Driver.UrlContains(RemoteFilterInUrl);

    protected override void WaitUntilLoaded() =>
        Driver.WaitUntil(() => Driver.UrlContains(UrlPart), "job search page is open");
}
