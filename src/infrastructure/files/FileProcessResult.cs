using System.Diagnostics;

namespace Codex.Infrastructure.Files;

/// <summary>
/// Represents the result of processing a file.
/// </summary>
[DebuggerDisplay("{FilePath,nq}")]
public class FileProcessResult
{
    /// <summary>
    /// Gets or sets the path of the processed file.
    /// </summary>
    public string FilePath { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the total number of lines in the file.
    /// </summary>
    public int TotalLines { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the total number of lines that were processed.
    /// </summary>
    public int TotalProcessedLines { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the time taken for processing the file in milliseconds.
    /// </summary>
    public long ProcessingCompletedInMilliseconds { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}