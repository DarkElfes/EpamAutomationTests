using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace PracticalTask1.Pages;

public sealed class InsightsPage(
    IWebDriver driver,
    ILogger logger
    ) : BasePage(driver, logger)
{
    private const int SwipeDistance = 600;

    // The first slider on the page is the hero carousel. Owl Carousel marks the slide on screen as "active"
    private static readonly By Carousel = By.CssSelector(".slider-ui-23 .owl-stage-outer");
    private static readonly By ActiveSlide = By.CssSelector(".slider-ui-23 .owl-item.active");
    private static readonly By SlideTitle = By.CssSelector(".text-ui-23");
    private static readonly By ReadMoreLink = By.CssSelector("a.slider-cta-link");


    public string ActiveSlideTitle =>
        Wait.Until(d =>
        {
            var title = NormalizeSpaces(d.FindElement(ActiveSlide).FindElement(SlideTitle).Text);
            return title.Length > 0 ? title : null;
        });

    /// <summary>Drags the carousel to the left (a mouse "swipe") and waits for the next slide each time.</summary>
    [AllureStep("Swipe the carousel {times} times")]
    public InsightsPage SwipeCarousel(int times)
    {
        for (var i = 0; i < times; i++)
        {
            var before = ActiveSlideTitle;
            Logger.Information("Swipe carousel {Swipe}/{Times} from slide '{Title}'", i + 1, times, before);
            var carousel = WaitVisible(Carousel);
            new Actions(Driver)
                .MoveToElement(carousel)
                .ClickAndHold()
                .MoveByOffset(-SwipeDistance / 2, 0)
                .MoveByOffset(-SwipeDistance / 2, 0)
                .Release()
                .Perform();
            Wait.Until(_ => ActiveSlideTitle != before);
        }

        return this;
    }

    [AllureStep("Click 'Read More' on the active slide")]
    public ArticlePage ReadMore()
    {
        Click("'Read More' on the active slide", () => Driver.FindElement(ActiveSlide).FindElement(ReadMoreLink));
        return Loaded(new ArticlePage(Driver, Logger));
    }

    protected override void WaitUntilLoaded()
        => Wait.Until(d => d.Url.Contains("/insights", StringComparison.OrdinalIgnoreCase));
}
