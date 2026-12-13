namespace TestAutomationFramework.Application.Data;

/// <summary>Data layer: the shape of TestData/testdata.json.</summary>
public sealed record TestDataSet
{
    public IReadOnlyList<JobSearchCriteria> JobSearch { get; init; } = [];
    public IReadOnlyList<PolicyDocument> PolicyDocuments { get; init; } = [];

    /// <summary>How many slides to move the Insights carousel forward, one test per value.</summary>
    public IReadOnlyList<int> CarouselSwipes { get; init; } = [];
}

/// <summary>What the user searches for on careers.epam.com.</summary>
public sealed record JobSearchCriteria(string Location, string Language);

/// <summary>A document linked in the footer's "Policies" section.</summary>
public sealed record PolicyDocument(string LinkText, string FileName);