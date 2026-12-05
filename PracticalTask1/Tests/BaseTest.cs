using OpenQA.Selenium;
using PracticalTask1.Config;
using PracticalTask1.Utils;

namespace PracticalTask1.Tests;

/// <summary>
/// xUnit creates a new instance of the test class for every test (and every data row), so each test gets its own
/// browser from this constructor. Dispose closes the browser after the test.
/// The test passes Driver into the first page object, and each page passes it on to the page it opens.
/// </summary>
public abstract class BaseTest : IDisposable
{
    private bool _disposed;

    protected BaseTest()
    {
        DownloadDirectory = ConfigReader.DownloadDirectory;
        Directory.CreateDirectory(DownloadDirectory);
        Driver = DriverFactory.Create(ConfigReader.GetActiveBrowser(), DownloadDirectory);
    }

    protected IWebDriver Driver { get; }

    protected string DownloadDirectory { get; }

    /// <summary>Saves HTML, a screenshot and the URL if the test fails, then rethrows.</summary>
    protected void RunWithDiagnostics(string name, Action test)
    {
        try
        {
            test();
        }
        catch
        {
            Diagnostics.Save(Driver, name);
            throw;
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            Driver.Quit();
            Driver.Dispose();
            // Downloaded files are kept so they can be checked after the run
        }

        _disposed = true;
    }}
