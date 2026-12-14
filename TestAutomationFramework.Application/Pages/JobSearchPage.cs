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

    public bool IsRemoteSelected => IsSelected(RemoteCheckbox);

    [AllureStep("Select location {location}")]
    public JobSearchPage SelectLocation(string location)
    {
        Click(LocationField);
        Click(LocationOption(location));
        return this;
    }

    [AllureStep("Enter keyword {keyword}")]
    public JobSearchPage EnterKeyword(string keyword)
    {
        _keyword = keyword;
        Type(KeywordInput, keyword);
        return this;
    }

    /// <summary>
    /// The form can re-render after loading and clear the typed keyword,
    /// so the keyword is typed again and Search clicked again until the search shows up in the URL.
    /// </summary>
    [AllureStep("Click Search")]
    public JobSearchPage Search()
    {
        WaitUntil(() =>
        {
            if (IsKeywordSearched())
            {
                return true;
            }

            if (!string.Equals(GetProperty(KeywordInput, "value"), _keyword, StringComparison.Ordinal))
            {
                Logger.Warning("Keyword field was cleared by the page, typing it again");
                Type(KeywordInput, _keyword);
            }

            Click(SearchButton);
            return TryWaitUntil(IsKeywordSearched, Settings.Timeouts.RetryAttempt, "search is in the URL");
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
        WaitUntil(() =>
        {
            if (IsRemoteFilterApplied())
            {
                return true;
            }

            if (!IsRemoteSelected)
            {
                Click(RemoteCheckboxLabel);
            }

            return TryWaitUntil(IsRemoteFilterApplied, Settings.Timeouts.RetryAttempt, "Remote filter is in the URL");
        }, "'Remote' filter is applied");
        return this;
    }

    [AllureStep("Open the last result")]
    public VacancyPage OpenLastResult()
    {
        WaitVisible(LastResultTitleLink, "search results are shown");
        Logger.Information("Open the last result: '{Title}'", GetText(LastResultTitleLink));
        Click(LastResultTitleLink);
        return Loaded(new VacancyPage(Driver));
    }

    /// <summary>The URL has the keyword URL-encoded (C# → C%23), and "search=Java" must not match "search=JavaScript".</summary>
    private bool IsKeywordSearched()
    {
        var query = new Uri(Url).Query.TrimStart('?').Split('&');
        return query.Any(p => p.StartsWith("search=", StringComparison.Ordinal)
            && string.Equals(Uri.UnescapeDataString(p["search=".Length..].Replace('+', ' ')), _keyword, StringComparison.OrdinalIgnoreCase));
    }

    private bool IsRemoteFilterApplied() => UrlContains(RemoteFilterInUrl);

    protected override void WaitUntilLoaded() =>
        WaitUntil(() => UrlContains(UrlPart), "job search page is open");
}
