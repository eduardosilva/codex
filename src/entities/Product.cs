using System.Diagnostics;

namespace Codex.Entities;

/// <summary>
/// Represents a product.
/// </summary>
[DebuggerDisplay("{Title,nq}")]
public class Product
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
    /// Gets or sets the description of the product.
    /// </summary>
    public string? Description { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the image link of the product.
    /// </summary>
    public string? ImageLink { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets the collection of associated markets.
    /// </summary>
    public ICollection<MarketProduct> Markets { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    public ICollection<MarketProductHistory> HistoricalPrice { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
