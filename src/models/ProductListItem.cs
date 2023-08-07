using System.Diagnostics;

namespace Codex.Models;

/// <summary>
/// Represents a product list item.
/// </summary>
[DebuggerDisplay("{Title,nq}")]
public class ProductListItem
{
    /// <summary>
    /// Gets or sets the ID of the product.
    /// </summary>
    public int Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the title of the product.
    /// </summary>
    public string Title { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the collection of market prices associated with the product.
    /// </summary>
    public IEnumerable<MarketPrice> Prices { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Represents a market price.
    /// </summary>
    public class MarketPrice
    {
        /// <summary>
        /// Gets or sets the name of the market.
        /// </summary>
        public string Name { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

        /// <summary>
        /// Gets or sets the price of the product in the market.
        /// </summary>
        public decimal Price { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
    }
}
