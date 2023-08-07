using System.Diagnostics;

namespace Codex.Tools.Crawler;

/// <summary>
/// Specifies a pattern for crawling content from HTML and extracting values for a property.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public class CrawlerAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CrawlerAttribute"/> class with the specified pattern.
    /// </summary>
    /// <param name="pattern">The pattern to match in the HTML content.</param>
    public CrawlerAttribute(string pattern) => Pattern = pattern;
    
    /// <summary>
    /// Initializes a new instance of the <see cref="CrawlerAttribute"/> class with the specified pattern and index.
    /// </summary>
    /// <param name="pattern">The pattern to match in the HTML content.</param>
    /// <param name="index">The index of the matched value to extract.</param>
    public CrawlerAttribute(string pattern, ushort index)
    {
        Pattern = pattern;
        Index = index;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="CrawlerAttribute"/> class with the specified pattern, culture name, and index.
    /// </summary>
    /// <param name="pattern">The pattern to match in the HTML content.</param>
    /// <param name="cultureName">The culture name used for extraction.</param>
    /// <param name="index">The index of the matched value to extract.</param>
    public CrawlerAttribute(string pattern, string cultureName, byte index)
    {
        Pattern = pattern;
        CultureName = cultureName;
        Index = index;
    }

    /// <summary>
    /// Gets the pattern to match in the HTML content.
    /// </summary>
    public string Pattern { [DebuggerStepThrough] get; }

    /// <summary>
    /// Gets the index of the matched value to extract.
    /// </summary>
    public ushort Index { [DebuggerStepThrough] get; }

    /// <summary>
    /// Gets the culture name used for extraction.
    /// </summary>
    public string CultureName { [DebuggerStepThrough] get; }
}
