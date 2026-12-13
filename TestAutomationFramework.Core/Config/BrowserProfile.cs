using TestAutomationFramework.Core.Driver;

namespace TestAutomationFramework.Core.Config;

public sealed record BrowserProfile
{
    public BrowserType Type { get; init; }
    public IReadOnlyList<string> Arguments { get; init; } = [];
}
