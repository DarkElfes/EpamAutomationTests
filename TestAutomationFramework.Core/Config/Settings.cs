using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace TestAutomationFramework.Core.Config;

/// <summary>
/// All framework settings, read once from appsettings.json and environment variables.
/// Rules for single values are attributes here; <see cref="SettingsValidator"/> checks them all at once.
/// </summary>
public sealed record Settings
{
    [Required, Url]
    public string BaseUrl { get; init; } = string.Empty;

    /// <summary>Key of the active profile in <see cref="Browsers"/>.</summary>
    [Required]
    public string Browser { get; init; } = string.Empty;

    [ValidateObjectMembers]
    public TimeoutSettings Timeouts { get; init; } = new();

    [ValidateObjectMembers]
    public DirectorySettings Directories { get; init; } = new();

    public IReadOnlyDictionary<string, BrowserProfile> Browsers { get; init; } =
        new Dictionary<string, BrowserProfile>(StringComparer.OrdinalIgnoreCase);

    /// <summary>The profile selected by <see cref="Browser"/>.</summary>
    public BrowserProfile ActiveBrowser => Browsers[Browser];
}

/// <summary>
/// Checks the attributes above, nested sections included ([ValidateObjectMembers]).
/// The code is generated at compile time, so no DI container is needed to call it.
/// </summary>
[OptionsValidator]
public sealed partial class SettingsValidator : IValidateOptions<Settings>;
