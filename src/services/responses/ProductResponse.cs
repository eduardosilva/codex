using System.Diagnostics;
using Codex.Entities;
using Codex.Tools.Crawler;

namespace Codex.Services.Responses;

/// <summary>
/// Represents a product response containing information retrieved from crawling.
/// </summary>
[DebuggerDisplay("Price: {Price,d}")]
public class ProductResponse
{
    /// <summary>
    /// Gets or sets the price of the product.
    /// </summary>
    [Crawler(pattern: @"""price"":""?(\d+.\d+)", cultureName: "en-US", index: 1)]
    [Crawler(pattern: "<meta property=\"product:price:amount\" content=\"(.*?)\"*.?/>", cultureName: "en-US", index: 1)]
    [Crawler(pattern: "(\"priceAmount\":)(.*?)(,)", cultureName: "en-US", index: 2)]
    public decimal Price { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }

    /// <summary>
    /// Copies the information from the <see cref="ProductResponse"/> to a <see cref="MarketProduct"/>.
    /// </summary>
    /// <param name="marketProduct">The <see cref="MarketProduct"/> to copy information to.</param>
    public void CopyInfoTo(MarketProduct marketProduct)
    {
        if (Price != marketProduct.Price)
        {
            marketProduct.UpdatePrice(Price);
        }
    }
}