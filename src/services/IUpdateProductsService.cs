namespace Codex.Services;

/// <summary>
/// Represents a service for processing and updating products asynchronously.
/// </summary>
public interface IUpdateProductsService
{
    /// <summary>
    /// Processes and updates products asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task ProcessingAsync();
}