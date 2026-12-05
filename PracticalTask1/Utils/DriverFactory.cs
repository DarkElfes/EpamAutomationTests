using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Chromium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using PracticalTask1.Config;

namespace PracticalTask1.Utils;

internal static class DriverFactory
{
    /// <summary>Creates a browser that saves downloads (PDFs included) to <paramref name="downloadDirectory"/> without asking.</summary>
    public static IWebDriver Create(BrowserProfile profile, string downloadDirectory) =>
        profile.Type.ToLowerInvariant() switch
        {
            "chrome" => new ChromeDriver(Configure(new ChromeOptions(), profile, downloadDirectory)),
            "edge" => new EdgeDriver(Configure(new EdgeOptions(), profile, downloadDirectory)),
            "firefox" => CreateFirefox(profile, downloadDirectory),
            _ => throw new ArgumentException($"Unsupported browser type: {profile.Type}")
        };

    private static T Configure<T>(T options, BrowserProfile profile, string downloadDirectory)
        where T : ChromiumOptions
    {
        options.AddArguments(profile.Arguments);
        options.AddUserProfilePreference("download.default_directory", downloadDirectory);
        options.AddUserProfilePreference("download.prompt_for_download", false);
        // Download PDFs instead of opening them in the built-in viewer
        options.AddUserProfilePreference("plugins.always_open_pdf_externally", true);
        return options;
    }

    private static FirefoxDriver CreateFirefox(BrowserProfile profile, string downloadDirectory)
    {
        var options = new FirefoxOptions();
        options.AddArguments(profile.Arguments);
        options.SetPreference("browser.download.folderList", 2);
        options.SetPreference("browser.download.dir", downloadDirectory);
        options.SetPreference("browser.helperApps.neverAsk.saveToDisk", "application/pdf");
        options.SetPreference("pdfjs.disabled", true);
        return new FirefoxDriver(options);
    }
}
