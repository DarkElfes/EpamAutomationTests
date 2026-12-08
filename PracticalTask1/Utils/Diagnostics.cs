namespace PracticalTask1.Utils;

public static class Diagnostics
{
    /// <summary>
    /// Saves the page HTML, a screenshot and the URL to the diagnostics folder. Best-effort.
    /// Returns the files that were saved, so they can be attached to the report.
    /// </summary>
    public static IReadOnlyList<string> Save(IWebDriver driver, string name)
    {
        var saved = new List<string>();
        try
        {
            var dir = ConfigReader.DiagnosticsDirectory;
            Directory.CreateDirectory(dir);
            var safeName = string.Concat(name.Split(Path.GetInvalidFileNameChars()));

            var screenshot = Path.Combine(dir, $"{safeName}.png");
            ((ITakesScreenshot)driver).GetScreenshot().SaveAsFile(screenshot);
            saved.Add(screenshot);

            var html = Path.Combine(dir, $"{safeName}.html");
            File.WriteAllText(html, driver.PageSource);
            saved.Add(html);

            var url = Path.Combine(dir, $"{safeName}.url.txt");
            File.WriteAllText(url, driver.Url);
            saved.Add(url);
        }
        catch (Exception ex) when (ex is WebDriverException or IOException or UnauthorizedAccessException)
        {
            // Diagnostics must never hide the original test failure
        }

        return saved;
    }
}
