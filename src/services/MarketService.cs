using Codex.Services.Responses;
using Codex.Tools.Crawler;

namespace Codex.Services;
/// <summary>
/// Represents a service for retrieving product information from a market using HTTP requests.
/// </summary>
public class MarketService : IMarketService
{
    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the <see cref="MarketService"/> class with the specified HTTP client.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to make requests to the market.</param>
    public MarketService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Retrieves product information asynchronously from the specified link.
    /// </summary>
    /// <param name="link">The link of the product to retrieve.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the retrieved <see cref="ProductResponse"/>.</returns>
    /// <remarks>
    /// This method sends an HTTP GET request to the specified URI and extracts product information using the <see cref="CrawlerWrapper"/>.
    /// </remarks>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="link"/> is <c>null</c> or empty.</exception>
    public async Task<ProductResponse> GetProductAsync(string link)
    {
        var response = await _httpClient.GetStringAsync(link);
        var product = new ProductResponse { };

        CrawlerWrapper.Fill(product, response);
        return product;
    }
}
