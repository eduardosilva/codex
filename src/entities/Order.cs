using System.Diagnostics;

namespace Codex.Entities;

/// <summary>
/// Represents an order.
/// </summary>
[DebuggerDisplay("{Id,nq}")]
public class Order
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Order"/> class.
    /// </summary>
    public Order()
    {

    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Order"/> class with a scheduled order.
    /// </summary>
    /// <param name="scheduledOrder">The associated scheduled order.</param>
    public Order(ScheduledOrder scheduledOrder)
    {
        ScheduledOrder = scheduledOrder;
        ScheduledOrder.Orders.Add(this);
        CreateDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Gets or sets the ID of the order.
    /// </summary>
    public int Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the creation date of the order.
    /// </summary>
    public DateTime CreateDate { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets the associated scheduled order.
    /// </summary>
    public ScheduledOrder ScheduledOrder { [DebuggerStepThrough] get; }
}
