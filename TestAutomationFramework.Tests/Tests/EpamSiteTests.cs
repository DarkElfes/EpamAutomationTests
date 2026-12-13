using Allure.Net.Commons.Attributes;
using TestAutomationFramework.Application.Pages;
using TestAutomationFramework.Core.Testing;
using TestAutomationFramework.Core.Utils;
using TestAutomationFramework.Tests.Data;

namespace TestAutomationFramework.Tests.Tests;

/// <summary>
/// Tests for epam.com. They only use page objects and Check; browser, URLs, timeouts and folders come from
/// appsettings.json (or TAF_* environment variables), test data from TestData/testdata.json.
/// </summary>
[AllureSuite("EPAM website")]
public sealed class EpamSiteTests : BaseTest
{
    private HomePage OpenHomePage() => new HomePage(Driver).Open().AcceptCookies();

    // Previous module: the career search test, refactored to Page Object
    [Theory]
    [MemberData(nameof(TestDataSource.JobSearch), MemberType = typeof(TestDataSource))]
    [AllureFeature("Careers")]
    [AllureStory("User can search for a position based on criteria")]
    public void UserCanSearchPositionByCriteria(string location, string language) =>
        RunTest($"{location}_{language}", () =>
        {
            JobSearchPage jobSearchPage = OpenHomePage()
                .GoToCareers()
                .StartSearch()
                .SelectLocation(location)
                .EnterKeyword(language)
                .Search()
                .SelectRemote();

            Check.That("'Remote' filter is selected", () =>
                Assert.True(jobSearchPage.IsRemoteSelected, "The 'Remote' filter is not selected."));

            VacancyPage vacancyPage = jobSearchPage.OpenLastResult();

            Check.That($"Vacancy page mentions '{language}'", () =>
                Assert.True(vacancyPage.WaitForText(language), $"The vacancy page does not mention '{language}'."));
        });

    [Theory]
    [MemberData(nameof(TestDataSource.PolicyDocuments), MemberType = typeof(TestDataSource))]
    [AllureFeature("Footer")]
    [AllureStory("Policy file can be downloaded")]
    public void PolicyFileCanBeDownloaded(string linkText, string fileName) =>
        RunTest(fileName, () =>
        {
            Downloads.DeleteIfExists(fileName);

            OpenHomePage()
                .ScrollToFooter()
                .ClickFooterLink(linkText);

            Check.That($"'{fileName}' is downloaded", () =>
                Assert.True(Downloads.WaitForFile(fileName),
                    $"'{fileName}' was not downloaded. Files found: {string.Join(", ", Downloads.List())}"));
        });

    [Theory]
    [MemberData(nameof(TestDataSource.CarouselSwipes), MemberType = typeof(TestDataSource))]
    [AllureFeature("Insights")]
    [AllureStory("Article title matches the title in the carousel")]
    public void ArticleTitleMatchesCarouselTitle(int swipes) =>
        RunTest($"{swipes}_swipes", () =>
        {
            InsightsPage insightsPage = OpenHomePage()
                .GoToInsights()
                .NextSlide(swipes);

            string carouselTitle = insightsPage.ActiveSlideTitle;
            Logger.Information("Noted carousel title: '{Title}'", carouselTitle);
            ArticlePage articlePage = insightsPage.ReadMore();

            // The carousel can show a shorter form of the title (e.g. only the subtitle), so the article heading must contain it
            Check.That($"Article title contains carousel title '{carouselTitle}'", () =>
                Assert.Contains(carouselTitle, articlePage.Title, StringComparison.OrdinalIgnoreCase));
        });
}
