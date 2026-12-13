using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Chromium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using TestAutomationFramework.Core.Config;

namespace TestAutomationFramework.Core.Driver;

/// <summary>
/// Creates a browser from a profile in the configuration. The only place with browser-specific code:
/// every browser saves downloads (PDFs included) to <c>downloadDirectory</c> without asking.
/// Selenium Manager finds or downloads the matching driver (and the browser itself, if it is not installed).
/// </summary>
public static class WebDriverFactory
{
    public static IWebDriver Create(BrowserProfile profile, string downloadDirectory)
    {
        IWebDriver driver = profile.Type switch
        {
            BrowserType.Chrome => new ChromeDriver(ConfigureChromium(new ChromeOptions(), profile, downloadDirectory)),
            BrowserType.Edge => new EdgeDriver(ConfigureChromium(new EdgeOptions(), profile, downloadDirectory)),
            BrowserType.Firefox => new FirefoxDriver(ConfigureFirefox(profile, downloadDirectory)),
            _ => throw new ArgumentOutOfRangeException(nameof(profile), profile.Type, "Unsupported browser type.")
        };

        driver.Manage().Window.Maximize();
        return driver;
    }

    private static T ConfigureChromium<T>(T options, BrowserProfile profile, string downloadDirectory)
        where T : ChromiumOptions
    {
        options.AddArguments(profile.Arguments);
        options.AddUserProfilePreference("download.default_directory", downloadDirectory);
        options.AddUserProfilePreference("download.prompt_for_download", false);
        // Download PDFs instead of opening them in the built-in viewer
        options.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
        return options;
    }

    private static FirefoxOptions ConfigureFirefox(BrowserProfile profile, string downloadDirectory)
    {
        var options = new FirefoxOptions();
        options.AddArguments(profile.Arguments);
        // 2 = use the folder from browser.download.dir
        options.SetPreference("browser.download.folderList", 2);
        options.SetPreference("browser.download.dir", downloadDirectory);
        options.SetPreference("browser.download.useDownloadDir", true);
        options.SetPreference("browser.download.always_ask_before_handling_new_types", false);
        options.SetPreference("browser.helperApps.neverAsk.saveToDisk", "application/pdf,application/octet-stream");
        // Download PDFs instead of opening them in the built-in viewer
        options.SetPreference("pdfjs.disabled", true);
        return options;
    }
}
