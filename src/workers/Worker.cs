
using System.Diagnostics;
using Newtonsoft.Json;

namespace Codex.Workers;

/// <summary>
/// Represents an abstract base class for implementing background workers with periodic execution of a processing task.
/// </summary>
public abstract class Worker : BackgroundService
{
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger _logger;
    private readonly Stopwatch _stopWatch = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="Worker"/> class.
    /// </summary>
    /// <param name="serviceScopeFactory">A service factory for creating service scopes.</param>
    /// <param name="logger">Logger for logging information.</param>
    protected Worker(IServiceScopeFactory serviceScopeFactory, ILogger logger)
    {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    /// <summary>
    /// Executes the background worker asynchronously.
    /// </summary>
    /// <param name="stoppingToken">A cancellation token to stop the execution.</param>
    /// <returns>A task representing the asynchronous execution.</returns>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                _stopWatch.Restart();

                try
                {
                    _logger.LogInformation("Starting process");
                    await ProcessingAsync(scope);
                }
                catch (Exception ex)
                {
                    var message = JsonConvert.SerializeObject(ex, new JsonSerializerSettings { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                    _logger.LogError("Error message: {Message}", message);
                }
                finally
                {
                    _logger.LogInformation("Time execution: {Elapsed}", _stopWatch.Elapsed);
                }
            }

            _logger.LogInformation("Worker will be sleeping for {SleepTime}", SleepTime);
            await Task.Delay(SleepTime, stoppingToken);
        }
    }

    /// <summary>
    /// Executes the processing task asynchronously.
    /// </summary>
    /// <param name="scope">The service scope for resolving dependencies.</param>
    /// <returns>A task representing the asynchronous execution of the processing task.</returns>
    protected abstract Task ProcessingAsync(IServiceScope scope);

    /// <summary>
    /// Gets the time interval between successive executions of the worker.
    /// </summary>
    protected abstract TimeSpan SleepTime { get; }
}
