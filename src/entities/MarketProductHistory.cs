
using System.Diagnostics;

namespace Codex.Entities;

/// <summary>
/// Represents the history of a product in a marketplace.
/// </summary>
[DebuggerDisplay("{MarketPlace}-{Product}-Price:{Price?.ToString(\"C\"),nq}")]
public class MarketProductHistory
{

    /// <summary>
    /// Gets or sets the ID of the associated product.
    /// </summary>
    public int ProductId { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the ID of the associated marketplace.
    /// </summary>
    public int MarketPlaceId { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the associated marketplace.
    /// </summary>
    public MarketPlace MarketPlace { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the associated product.
    /// </summary>
    public Product Product { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the price of the product.
    /// </summary>
    public decimal Price { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the creation date of the history entry.
    /// </summary>
    public DateTime CreateDate { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}