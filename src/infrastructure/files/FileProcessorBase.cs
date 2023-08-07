using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace Codex.Infrastructure.Files;

/// <summary>
/// Provides a template for processing files with common functionality.
/// </summary>
public abstract class FileProcessorBase : IDisposable
{
    private ILogger _logger;
    private SHA1 _sha1;

    /// <summary>
    /// Initializes a new instance of the <see cref="FileProcessorBase"/> class.
    /// </summary>
    /// <param name="logger">The logger to use for logging messages.</param>
    public FileProcessorBase(ILogger logger)
    {
        _logger = logger;
        _sha1 = SHA1.Create();
    }

    /// <summary>
    /// Processes the specified file asynchronously and returns the processing result.
    /// </summary>
    /// <param name="filePath">The path to the file to be processed.</param>
    /// <param name="ignoreDuplicateLines">Determines whether duplicate lines should be ignored during processing.</param>
    /// <returns>The result of processing the file.</returns>
    public FileProcessResult ProcessFile(string filePath, bool ignoreDuplicateLines = true)
    {
        using (var reader = new StreamReader(filePath))
        {
            var result = ProcessFile(fileName: filePath, reader, ignoreDuplicateLines);
            return result;
        }
    }

    /// <summary>
    /// Processes the specified file using the provided <see cref="StreamReader"/> and returns the processing result.
    /// </summary>
    /// <param name="fileName">The name of the file being processed.</param>
    /// <param name="reader">The <see cref="StreamReader"/> used to read the file content.</param>
    /// <param name="ignoreDuplicateLines">Determines whether duplicate lines should be ignored during processing.</param>
    /// <returns>The result of processing the file.</returns>
    public FileProcessResult ProcessFile(string fileName, StreamReader reader, bool ignoreDuplicateLines)
    {
        var stopwatch = Stopwatch.StartNew();
        var result = new FileProcessResult { FilePath = fileName };
        var processedHashLines = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string? line;
        var lineNumber = 1;
        while ((line = reader.ReadLine()) != null)
        {
            result.TotalLines++;
            if (ignoreDuplicateLines)
            {
                var hash = GenerateSHA1(line);
                if (processedHashLines.Contains(hash))
                {
                    string? truncatedLine = line.Length > 50 ? $"{line.Substring(0, 50)}..." : line;
                    _logger.LogDebug("Line {lineNumber} is duplicated: {line}", lineNumber, truncatedLine);
                    continue;
                }
                processedHashLines.Add(hash);
            }

            ProcessLine(line);
            result.TotalProcessedLines++;
        }

        stopwatch.Stop();
        _logger.LogInformation("File processing completed in {ElapsedTime} milliseconds.", stopwatch.ElapsedMilliseconds);
        return result;
    }

    /// <summary>
    /// Processes a single line of the file content.
    /// </summary>
    /// <param name="line">The line to process.</param>
    protected abstract void ProcessLine(string line);

    /// <summary>
    /// Generates the SHA-1 hash value for the given input string.
    /// </summary>
    /// <param name="input">The input string to hash.</param>
    /// <returns>The SHA-1 hash value as a hexadecimal string.</returns>
    public string GenerateSHA1(string input)
    {
        var inputBytes = Encoding.UTF8.GetBytes(input);
        var hashBytes = _sha1.ComputeHash(inputBytes);

        // Convert the byte array to a hexadecimal string
        var sb = new StringBuilder();
        foreach (var b in hashBytes)
        {
            sb.Append(b.ToString("x2"));
        }
        return sb.ToString();
    }

    /// <summary>
    /// Releases the resources used by the <see cref="FileProcessorBase"/>.
    /// </summary>
    public void Dispose()
    {
        _sha1.Dispose();
    }
}
