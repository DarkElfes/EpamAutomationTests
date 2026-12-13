using System.ComponentModel.DataAnnotations;

namespace TestAutomationFramework.Core.Config;

public sealed record TimeoutSettings
{
    /// <summary>Wait for elements, pages and conditions.</summary>
    [Range(1, int.MaxValue)]
    public int DefaultSeconds { get; init; }

    /// <summary>Wait for something that may not appear at all (e.g. a cookie banner).</summary>
    [Range(1, int.MaxValue)]
    public int OptionalElementSeconds { get; init; }

    /// <summary>One attempt of an action that is retried until it takes effect (e.g. a click swallowed by a re-render).</summary>
    [Range(1, int.MaxValue)]
    public int RetryAttemptSeconds { get; init; }

    /// <summary>How often waits check their condition.</summary>
    [Range(1, int.MaxValue)]
    public int PollingMilliseconds { get; init; }

    public TimeSpan Default => TimeSpan.FromSeconds(DefaultSeconds);
    public TimeSpan OptionalElement => TimeSpan.FromSeconds(OptionalElementSeconds);
    public TimeSpan RetryAttempt => TimeSpan.FromSeconds(RetryAttemptSeconds);
    public TimeSpan Polling => TimeSpan.FromMilliseconds(PollingMilliseconds);
}
