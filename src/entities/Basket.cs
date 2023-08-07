using System.Diagnostics;

namespace Codex.Entities;

/// <summary>
/// Represents a basket containing items.
/// </summary>
[DebuggerDisplay("{Id,nq}")]
public class Basket
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Basket"/> class.
    /// </summary>
    public Basket()
    {
        Items = new List<BasketItem>();
    }

    public int ScheduledOrderId { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    public int Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the collection of items in the basket.
    /// </summary>
    public ICollection<BasketItem> Items { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
