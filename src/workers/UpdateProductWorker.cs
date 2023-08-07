using Codex.Services;
using Newtonsoft.Json;

namespace Codex.Workers;

/// <summary>
/// Represents a worker that periodically updates products using a business service.
/// </summary>
public class UpdateProductsWorker : Worker
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateProductsWorker"/> class.
    /// </summary>
    /// <param name="serviceScopeFactory">A service factory for creating service scopes.</param>
    /// <param name="logger">Logger for logging information.</param>
    public UpdateProductsWorker(IServiceScopeFactory serviceScopeFactory, ILogger<UpdateProductsWorker> logger)
        : base(serviceScopeFactory, logger)
    {
    }

    /// <summary>
    /// Gets the time interval between successive executions of the worker.
    /// </summary>
    protected override TimeSpan SleepTime => TimeSpan.FromDays(1);

    /// <summary>
    /// Executes the product update process asynchronously.
    /// </summary>
    /// <param name="scope">The service scope for resolving dependencies.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    protected override Task ProcessingAsync(IServiceScope scope)
    {
        var service = scope.ServiceProvider.GetRequiredService<IUpdateProductsService>();
        return service.ProcessingAsync();
    }
}
