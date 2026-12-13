using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using TestAutomationFramework.Core.Config;

namespace TestAutomationFramework.Core.Utils;

/// <summary>Files downloaded by the browser to Directories:Downloads.</summary>
public static class Downloads
{
    // Browsers write to a temporary file first and rename it when the download completes
    private static readonly string[] PartialExtensions = [".crdownload", ".part", ".tmp"];

    private static Settings Settings => Configuration.Settings;

    /// <summary>
    /// Deletes the file left from an earlier run, so it can't make the test pass
    /// (and the browser doesn't save the new one as "name (1).pdf").
    /// </summary>
    public static void DeleteIfExists(string fileName) =>
        File.Delete(Path.Combine(Settings.Directories.Downloads, fileName));

    /// <summary>Waits until <paramref name="fileName"/> is fully downloaded. Returns false if it isn't within the default timeout.</summary>
    public static bool WaitForFile(string fileName)
    {
        var directory = Settings.Directories.Downloads;
        var path = Path.Combine(directory, fileName);
        var wait = new DefaultWait<string>(directory)
        {
            Timeout = Settings.Timeouts.Default,
            PollingInterval = Settings.Timeouts.Polling
        };

        // Only this download's own partial files count: leftovers of an aborted earlier run must not block the wait
        var partialFiles = PartialExtensions.Select(ext => path + ext).ToArray();
        try
        {
            return wait.Until(_ =>
                File.Exists(path)
                && new FileInfo(path).Length > 0
                && !partialFiles.Any(File.Exists));
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    public static IReadOnlyList<string> List() =>
        Directory.GetFiles(Settings.Directories.Downloads).Select(f => Path.GetFileName(f)).ToList();
}
