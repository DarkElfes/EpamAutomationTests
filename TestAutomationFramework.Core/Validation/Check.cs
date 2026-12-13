using Allure.Net.Commons;
using Serilog;

namespace TestAutomationFramework.Core.Validation;

/// <summary>
/// Validation layer: runs an assertion as a step in the Allure report and logs whether it passed or failed.
/// Assertions live in tests and go through here; page objects only return values.
/// </summary>
public sealed class Check(ILogger logger)
{
    public void That(string description, Action assertion)
    {
        try
        {
            AllureApi.Step($"Check: {description}", assertion);
            logger.Information("Assert PASSED: {Description}", description);
        }
        catch (Exception ex)
        {
            logger.Error("Assert FAILED: {Description}. {Message}", description, ex.Message);
            throw;
        }
    }
}
