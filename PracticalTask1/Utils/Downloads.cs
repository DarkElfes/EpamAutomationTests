using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace PracticalTask1.Utils;

public static class Downloads
{
    // Browsers write to a temporary file first and rename it when the download completes
    private static readonly string[] PartialExtensions = [".crdownload", ".part", ".tmp"];

    /// <summary>
    /// Deletes the file left from an earlier run, so it can't make the test pass
    /// (and the browser doesn't save the new one as "name (1).pdf").
    /// </summary>
    public static void DeleteIfExists(string directory, string fileName) =>
        File.Delete(Path.Combine(directory, fileName));

    /// <summary>Waits until <paramref name="fileName"/> is fully downloaded to <paramref name="directory"/>.</summary>
    public static bool WaitForFile(string directory, string fileName, TimeSpan timeout)
    {
        var path = Path.Combine(directory, fileName);
        var wait = new DefaultWait<string>(directory) { Timeout = timeout, PollingInterval = TimeSpan.FromMilliseconds(250) };
        try
        {
            return wait.Until(dir =>
                File.Exists(path)
                && new FileInfo(path).Length > 0
                && !Directory.EnumerateFiles(dir).Any(f => PartialExtensions.Contains(Path.GetExtension(f))));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }
}
