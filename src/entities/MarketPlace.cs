using System.Diagnostics;

namespace Codex.Entities;

/// <summary>
/// Represents a marketplace.
/// </summary>
[DebuggerDisplay("{Name,nq}")]
public class MarketPlace
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MarketPlace"/> class.
    /// </summary>
    public MarketPlace()
    {
        Products = new List<MarketProduct>();
    }
    /// <summary>
    /// Gets or sets the ID of the marketplace.
    /// </summary>
    public int Id { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the Name of the marketplace.
    /// </summary>
    public string Name { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Gets or sets the collection of products associated with the marketplace.
    /// </summary>
    public ICollection<MarketProduct> Products { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}
