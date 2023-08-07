using System.Diagnostics;

namespace Codex.Entities;
/// <summary>
/// Represents an item in a basket.
/// </summary>
[DebuggerDisplay("{Product}-Amount:{Amount?.ToString(\"C\"),nq}")]
public class BasketItem
{

    public int BasketId { get; set; }
    public int MarketPlaceId { get; set; }
    public int ProductId { get; set; }

    /// <summary>
    /// Gets or sets the associated basket.
    /// </summary>
    public Basket Basket { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the associated product.
    /// </summary>
    public MarketProduct Product { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the amount of the item.
    /// </summary>
    public ushort Amount { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
