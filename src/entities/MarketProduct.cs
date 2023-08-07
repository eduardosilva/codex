using System.Diagnostics;

namespace Codex.Entities;

/// <summary>
/// Represents a product in a marketplace.
/// </summary>
[DebuggerDisplay("{MarketPlace}-{Product}-Price:{Price?.ToString(\"C\"),nq}")]
public class MarketProduct
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MarketProduct"/> class.
    /// </summary>
    public MarketProduct()
    {
        PriceHistories = new List<MarketProductHistory>();
    }

    /// <summary>
    /// Gets or sets the ID of the associated marketplace.
    /// </summary>
    public int MarketPlaceId { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the associated marketplace.
    /// </summary>
    public MarketPlace MarketPlace { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the ID of the associated product.
    /// </summary>
    public int ProductId { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the associated product.
    /// </summary>
    public Product Product { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the link to the product.
    /// </summary>
    public string Link { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the price of the product.
    /// </summary>
    public decimal? Price { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the creation date of the product.
    /// </summary>
    public DateTime CreateDate { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the collection of price histories for the product.
    /// </summary>
    public ICollection<MarketProductHistory> PriceHistories { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the collection of baskets containing the product.
    /// </summary>
    public ICollection<Basket> Baskets { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Updates the price of the product and adds a new price history entry.
    /// </summary>
    /// <param name="price">The new price of the product.</param>
    public void UpdatePrice(decimal price)
    {
        Price = price;
        PriceHistories.Add(new MarketProductHistory
        {
            Price = price,
            CreateDate = DateTime.UtcNow
        });
    }
}