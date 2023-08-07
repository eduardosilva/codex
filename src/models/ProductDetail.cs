using System.Diagnostics;

namespace Codex.Models;

/// <summary>
/// Represents detailed information about a product, including its identifier, title, and price history.
/// </summary>
[DebuggerDisplay($"Id - Title,nq}}")]
public class ProductDetail
{
    /// <summary>
    /// Gets or sets the unique identifier of the product.
    /// </summary>
    public int Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the title of the product.
    /// </summary>
    public string Title { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the collection of price history entries for the product.
    /// </summary>
    public ICollection<ProductPriceHistory> Prices { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Represents a historical price entry for a product, including the date and price value.
    /// </summary>
    public class ProductPriceHistory
    {
        /// <summary>
        /// Gets or sets the date of the historical price entry.
        /// </summary>
        public DateTime Date { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

        /// <summary>
        /// Gets or sets the price value for the historical price entry.
        /// </summary>
        public decimal Price { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
    }
}