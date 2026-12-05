using PracticalTask1.Config;
using PracticalTask1.Pages;
using PracticalTask1.Utils;

namespace PracticalTask1.Tests;

public sealed class EpamSiteTests : BaseTest
{
    private HomePage OpenHomePage() => new HomePage(Driver).Open().AcceptCookies();

    // Tasks 1 & 2: the career search test from the previous module, refactored to Page Object
    [Theory]
    [InlineData("All available countries", "Java")]
    [InlineData("All available countries", "Python")]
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

            Assert.True(jobSearchPage.IsRemoteSelected, "The 'Remote' filter is not selected.");

            VacancyPage vacancyPage = jobSearchPage.OpenLastResult();

            Assert.True(vacancyPage.WaitForText(language), $"The vacancy page does not mention '{language}'.");
        });

    // Task 3
    [Theory]
    [InlineData("Code of Ethical Conduct (PDF)", "Code_of_Ethical_Conduct.pdf")]
    public void PolicyFileCanBeDownloaded(string linkText, string fileName) =>
        RunWithDiagnostics($"download_{fileName}", () =>
        {
            Downloads.DeleteIfExists(DownloadDirectory, fileName);

            OpenHomePage()
                .ScrollToFooter()
                .ClickFooterLink(linkText);

            Assert.True(
                Downloads.WaitForFile(DownloadDirectory, fileName, TimeSpan.FromSeconds(ConfigReader.TimeoutSeconds)),
                $"'{fileName}' was not downloaded. Files found: {string.Join(", ", Directory.GetFiles(DownloadDirectory).Select(Path.GetFileName))}");
        });

    // Task 4
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public void ArticleTitleMatchesCarouselTitle(int swipes) =>
        RunWithDiagnostics($"carousel_{swipes}", () =>
        {
            InsightsPage insightsPage = OpenHomePage()
                .GoToInsights()
                .SwipeCarousel(swipes);

            string carouselTitle = insightsPage.ActiveSlideTitle;
            ArticlePage articlePage = insightsPage.ReadMore();

            // The carousel can show a shorter form of the title (e.g. only the subtitle), so the article heading must contain it
            Assert.Contains(carouselTitle, articlePage.Title, StringComparison.OrdinalIgnoreCase);
        });
}
