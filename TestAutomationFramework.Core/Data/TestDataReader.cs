using System.Text.Json;
using TestAutomationFramework.Core.Config;

namespace TestAutomationFramework.Core.Data;

/// <summary>Data layer: reads test data from JSON files in the folder set by Directories:TestData.</summary>
public static class TestDataReader
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static T Read<T>(string fileName)
    {
        var path = Path.Combine(Configuration.Settings.Directories.TestData, fileName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Test data file not found: {path}", path);
        }

        return JsonSerializer.Deserialize<T>(File.ReadAllText(path), Options)
            ?? throw new InvalidOperationException($"Test data file is empty: {path}");
    }
}
