using Codex.Services.Responses;

namespace Codex.Services;

/// <summary>
/// Represents a service for retrieving product information from a market.
/// </summary>
public interface IMarketService
{
    /// <summary>
    /// Retrieves product information asynchronously from the specified link.
    /// </summary>
    /// <param name="link">The link to the product.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the retrieved <see cref="ProductResponse"/>.</returns>
    Task<ProductResponse> GetProductAsync(string link);
}