namespace TestAutomationFramework.Application.Pages;

/// <summary>epam.com/insights with the hero carousel.</summary>
public sealed class InsightsPage(WebDriverWrapper driver) : BasePage(driver)
{
    private const string UrlPart = "/insights";

    // The first slider on the page is the hero carousel. Owl Carousel marks the slide on screen as "active"
    private static readonly By NextArrow = By.CssSelector(".slider-ui-23 .slider__right-arrow");
    private static readonly By ActiveSlideTitleText = By.CssSelector(".slider-ui-23 .owl-item.active .text-ui-23");
    private static readonly By ActiveSlideReadMore = By.CssSelector(".slider-ui-23 .owl-item.active a.slider-cta-link");

    public string ActiveSlideTitle =>
        WaitFor(() =>
        {
            var title = GetText(ActiveSlideTitleText).NormalizeSpaces();
            return title.Length > 0 ? title : null;
        }, "active slide has a title");

    /// <summary>Moves the carousel forward with the "next" arrow and waits for the next slide each time.</summary>
    [AllureStep("Move the carousel {times} slides forward")]
    public InsightsPage NextSlide(int times)
    {
        for (var i = 1; i <= times; i++)
        {
            var before = ActiveSlideTitle;
            Logger.Information("Next slide {Step}/{Times} from slide '{Title}'", i, times, before);
            Click(NextArrow);
            WaitUntil(() => ActiveSlideTitle != before, "the next slide is shown");
            // The slide is marked active as soon as it starts to move; acting before it stops can hit the wrong spot
            WaitUntilStill(ActiveSlideReadMore, "the active slide");
        }

        return this;
    }

    [AllureStep("Click 'Read More' on the active slide")]
    public ArticlePage ReadMore()
    {
        Click(ActiveSlideReadMore);
        return Loaded(new ArticlePage(Driver));
    }

    protected override void WaitUntilLoaded() =>
        WaitUntil(() => UrlContains(UrlPart), "Insights page is open");
}
