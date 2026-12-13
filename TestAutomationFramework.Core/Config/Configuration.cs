using Microsoft.Extensions.Configuration;

namespace TestAutomationFramework.Core.Config;

/// <summary>
/// Reads the settings once per test run and checks all of them at once, so a broken config fails
/// at the first test with the full list of problems instead of somewhere in the middle of a run.
/// Settings are not reloaded during a run on purpose: every test in a run must use the same values.
///
/// Sources, later ones override earlier ones:
///   1. appsettings.json next to the test assembly
///   2. environment variables with the TAF_ prefix, sections separated by "__",
///      e.g. TAF_Browser=firefox or TAF_Timeouts__DefaultSeconds=30
/// </summary>
public static class Configuration
{
    // Only TAF_* variables are read, so the rest of the environment (Path, TEMP...) stays out of the settings
    private const string EnvironmentPrefix = "TAF_";
    private const string FileName = "appsettings.json";

    /// <summary>Read on first use and kept for the whole run.</summary>
    public static Settings Settings { get; } = Load();

    private static Settings Load()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile(FileName, optional: false)
            .AddEnvironmentVariables(EnvironmentPrefix)
            .Build();

        var settings = configuration.Get<Settings>()
            ?? throw new InvalidOperationException($"{FileName} is empty.");

        Validate(settings);

        return settings with
        {
            // Look up browser profiles regardless of case: "Firefox" and "firefox" are the same profile
            Browsers = new Dictionary<string, BrowserProfile>(settings.Browsers, StringComparer.OrdinalIgnoreCase),
            Directories = new DirectorySettings
            {
                Downloads = FullPath(settings.Directories.Downloads),
                Logs = FullPath(settings.Directories.Logs),
                Diagnostics = FullPath(settings.Directories.Diagnostics),
                TestData = FullPath(settings.Directories.TestData)
            }
        };
    }

    /// <summary>Attribute rules from <see cref="SettingsValidator"/> plus the check that the selected browser has a profile.</summary>
    private static void Validate(Settings settings)
    {
        var result = new SettingsValidator().Validate(null, settings);
        var errors = new List<string>(result.Failures ?? []);

        if (!settings.Browsers.Keys.Contains(settings.Browser, StringComparer.OrdinalIgnoreCase))
        {
            errors.Add($"Browser '{settings.Browser}' has no profile in Browsers. Available: {string.Join(", ", settings.Browsers.Keys)}.");
        }

        if (errors.Count > 0)
        {
            throw new InvalidOperationException(
                $"Invalid configuration ({FileName} / {EnvironmentPrefix}* environment variables):{Environment.NewLine}- "
                + string.Join($"{Environment.NewLine}- ", errors));
        }
    }

    /// <summary>Browsers need absolute paths, so relative ones are resolved from the build output folder.</summary>
    private static string FullPath(string path) => Path.GetFullPath(path, AppContext.BaseDirectory);
}
