namespace TestAutomationFramework.Core.Utils;

public static class TextExtensions
{
    /// <summary>Collapses line breaks and repeated spaces into single spaces (rendered text often has them).</summary>
    public static string NormalizeSpaces(this string text) =>
        string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
