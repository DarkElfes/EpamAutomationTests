using TestAutomationFramework.Application.Data;
using TestAutomationFramework.Core.Data;

namespace TestAutomationFramework.Tests.Data;

/// <summary>
/// Feeds the theories from TestData/testdata.json.
/// Rows are passed as plain values (strings, numbers): xUnit can then list and run each row separately.
/// </summary>
public static class TestDataSource
{
    private const string FileName = "testdata.json";

    private static readonly Lazy<TestDataSet> Data = new(() => TestDataReader.Read<TestDataSet>(FileName));

    public static TheoryData<string, string> JobSearch =>
        ToTheoryData(Data.Value.JobSearch, c => (c.Location, c.Language));

    public static TheoryData<string, string> PolicyDocuments =>
        ToTheoryData(Data.Value.PolicyDocuments, d => (d.LinkText, d.FileName));

    public static TheoryData<int> CarouselSwipes => new(Data.Value.CarouselSwipes);

    private static TheoryData<string, string> ToTheoryData<T>(IEnumerable<T> rows, Func<T, (string, string)> map)
    {
        var data = new TheoryData<string, string>();
        foreach (var (first, second) in rows.Select(map))
        {
            data.Add(first, second);
        }

        return data;
    }
}
