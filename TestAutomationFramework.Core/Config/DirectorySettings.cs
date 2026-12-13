using System.ComponentModel.DataAnnotations;

namespace TestAutomationFramework.Core.Config;

/// <summary>Folders used by the framework. Relative paths are resolved from the build output folder.</summary>
public sealed record DirectorySettings
{
    [Required] public string Downloads { get; init; } = string.Empty;
    [Required] public string Logs { get; init; } = string.Empty;
    [Required] public string Diagnostics { get; init; } = string.Empty;
    [Required] public string TestData { get; init; } = string.Empty;
}
