using TestAutomationFramework.Core.Driver;

namespace TestAutomationFramework.Core.Utils;

public static class Diagnostics
{
    /// <summary>
    /// Saves a screenshot, the page HTML and the URL to the diagnostics folder, named after the test and the browser,
    /// so runs in different browsers don't overwrite each other. Best-effort: never hides the original failure.
    /// Returns the saved files, so they can be attached to the report.
    /// </summary>
    public static IReadOnlyList<string> Save(WebDriverWrapper driver, string name)
    {
        var saved = new List<string>();
        try
        {
            var dir = driver.Settings.Directories.Diagnostics;
            Directory.CreateDirectory(dir);
            var safeName = string.Concat($"{name}_{driver.BrowserType}".Split(Path.GetInvalidFileNameChars()));

            var screenshot = Path.Combine(dir, $"{safeName}.png");
            File.WriteAllBytes(screenshot, driver.TakeScreenshot());
            saved.Add(screenshot);

            var html = Path.Combine(dir, $"{safeName}.html");
            File.WriteAllText(html, driver.PageSource);
            saved.Add(html);

            var url = Path.Combine(dir, $"{safeName}.url.txt");
            File.WriteAllText(url, driver.Url);
            saved.Add(url);
        }
        catch (Exception ex) when (ex is OpenQA.Selenium.WebDriverException or InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            driver.Logger.Warning(ex, "Could not save diagnostics");
        }

        return saved;
    }
}
