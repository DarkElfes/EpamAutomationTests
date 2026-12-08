using PracticalTask1.Pages;
using PracticalTask1.Utils;

namespace PracticalTask1.Tests;

[AllureSuite("EPAM website")]
public sealed class EpamSiteTests : BaseTest
{
    private HomePage OpenHomePage() => new HomePage(Driver, Logger).Open().AcceptCookies();

    // Tasks 1 & 2: the career search test from the previous module, refactored to Page Object
    [Theory]
    [InlineData("All available countries", "Java")]
    [InlineData("All available countries", "Python")]
    [AllureFeature("Careers")]
    [AllureStory("User can search for a position based on criteria")]
    public void UserCanSearchPositionByCriteria(string location, string language) =>
        RunWithDiagnostics($"{location}_{language}", () =>
        {
            JobSearchPage jobSearchPage = OpenHomePage()
                .GoToCareers()
                .StartSearch()
                .SelectLocation(location)
                .EnterKeyword(language)
                .Search()
                .SelectRemote();

            Verify("'Remote' filter is selected", () =>
                Assert.True(jobSearchPage.IsRemoteSelected, "The 'Remote' filter is not selected."));

            VacancyPage vacancyPage = jobSearchPage.OpenLastResult();

            Verify($"Vacancy page mentions '{language}'", () =>
                Assert.True(vacancyPage.WaitForText(language), $"The vacancy page does not mention '{language}'."));
        });

    // Task 3
    [Theory]
    [InlineData("Code of Ethical Conduct (PDF)", "Code_of_Ethical_Conduct.pdf")]
    [AllureFeature("Footer")]
    [AllureStory("Policy file can be downloaded")]
    public void PolicyFileCanBeDownloaded(string linkText, string fileName) =>
        RunWithDiagnostics($"download_{fileName}", () =>
        {
            Downloads.DeleteIfExists(DownloadDirectory, fileName);

            OpenHomePage()
                .ScrollToFooter()
                .ClickFooterLink(linkText);

            Verify($"'{fileName}' is downloaded", () =>
                Assert.True(
                    Downloads.WaitForFile(DownloadDirectory, fileName, TimeSpan.FromSeconds(ConfigReader.TimeoutSeconds)),
                    $"'{fileName}' was not downloaded. Files found: {string.Join(", ", Directory.GetFiles(DownloadDirectory).Select(Path.GetFileName))}"));
        });

    // Task 4
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [AllureFeature("Insights")]
    [AllureStory("Article title matches the title in the carousel")]
    public void ArticleTitleMatchesCarouselTitle(int swipes) =>
        RunWithDiagnostics($"carousel_{swipes}", () =>
        {
            InsightsPage insightsPage = OpenHomePage()
                .GoToInsights()
                .SwipeCarousel(swipes);

            string carouselTitle = insightsPage.ActiveSlideTitle;
            Logger.Information("Noted carousel title: '{Title}'", carouselTitle);
            ArticlePage articlePage = insightsPage.ReadMore();

            // The carousel can show a shorter form of the title (e.g. only the subtitle), so the article heading must contain it
            Verify($"Article title contains carousel title '{carouselTitle}'", () =>
                Assert.Contains(carouselTitle, articlePage.Title, StringComparison.OrdinalIgnoreCase));
        });
}
