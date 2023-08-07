using System.Diagnostics;

namespace Codex.Entities;

/// <summary>
/// Represents a scheduled order.
/// </summary>
[DebuggerDisplay("{Id,nq}")]
public class ScheduledOrder
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScheduledOrder"/> class.
    /// </summary>
    public ScheduledOrder()
    {
        Orders = new List<Order>();
    }

    /// <summary>
    /// Gets or sets the ID of the scheduled order.
    /// </summary>
    public int Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the associated user.
    /// </summary>
    public User User { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the associated basket.
    /// </summary>
    public Basket Basket { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the scheduler type.
    /// </summary>
    public SchedulerType SchedulerType { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the base date of the scheduled order.
    /// </summary>
    public DateTime BaseDate { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets the collection of associated orders.
    /// </summary>
    public ICollection<Order> Orders { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Checks if an order can be generated based on the scheduler type and order history.
    /// </summary>
    /// <returns><c>true</c> if an order can be generated; otherwise, <c>false</c>.</returns>
    public bool CanGenerateOrder()
    {
        if (SchedulerType == SchedulerType.Monthly)
            return !Orders.Any(_ => _.CreateDate > DateTime.UtcNow.FirstDayOfMonth());

        return !Orders.Any(_ => _.CreateDate > DateTime.UtcNow.FirstDayOfWeek());
    }
}
