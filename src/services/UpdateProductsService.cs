using Codex.Infrastructure.Databases;
using Codex.Infrastructure.Logs;
using Microsoft.EntityFrameworkCore;

namespace Codex.Services;

/// <summary>
/// Represents a service for processing and updating products from a market asynchronously.
/// </summary>
public class UpdateProductsService : IUpdateProductsService
{
    private readonly DataContext _dataContext;
    private readonly IMarketService _marketService;
    private readonly ILogger<UpdateProductsService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateProductsService"/> class.
    /// </summary>
    /// <param name="dataContext">The data context.</param>
    /// <param name="marketService">The market service for retrieving product information.</param>
    /// <param name="logger">The logger for logging.</param>
    public UpdateProductsService(DataContext dataContext, IMarketService marketService, ILogger<UpdateProductsService> logger)
    {
        _dataContext = dataContext;
        _marketService = marketService;
        _logger = logger;
    }

    /// <summary>
    /// Processes and updates products asynchronously.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task ProcessingAsync()
    {
        // Get Products
        var products = await _dataContext.MarketPlaces.SelectMany(_ => _.Products)
                                                      .Include(_ => _.Product)
                                                      .ToArrayAsync();
        // Get Market Products Info
        var eventId = new EventId(LogEvents.UpdateProductPrice);
        foreach (var product in products)
        {
            try
            {
                _logger.BeginScope($"product-id: { product.ProductId } - url: { product.Link }");

                var serviceResponse = await _marketService.GetProductAsync(product.Link);
                serviceResponse.CopyInfoTo(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(eventId, exception: ex, message: "Error to load product price");
            }
        }

        await _dataContext.SaveChangesAsync();
    }
}
