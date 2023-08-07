namespace Codex.Entities;

/// <summary>
/// Represents the type of scheduler for a scheduled order.
/// </summary>
public enum SchedulerType
{
    /// <summary>
    /// The order is scheduled monthly.
    /// </summary>
    Monthly,

    /// <summary>
    /// The order is scheduled weekly.
    /// </summary>
    Weekly
}