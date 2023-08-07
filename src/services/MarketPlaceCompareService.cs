namespace Codex.Services;

public class MarketPlaceCompareService : IMarketPlaceCompareService
{
    // public Marketplace FindCheapestMarketplace(List<Product> products, List<Price> prices, List<Marketplace> marketplaces)
    // {
    //     var marketplaceTotalPrices = new Dictionary<int, decimal>();

    //     foreach (var marketplace in marketplaces)
    //     {
    //         var total = 0.0M;
    //         foreach (var product in products)
    //         {
    //             var price = prices.FirstOrDefault(p => p.ProductId == product.Id && p.MarketplaceId == marketplace.Id);
    //             if (price != null)
    //             {
    //                 total += price.Value;
    //             }
    //         }
    //         marketplaceTotalPrices.Add(marketplace.Id, total);
    //     }

    //     var cheapestMarketplaceId = marketplaceTotalPrices.OrderBy(kvp => kvp.Value).First().Key;
    //     return marketplaces.FirstOrDefault(m => m.Id == cheapestMarketplaceId);
    // }
}

public interface IMarketPlaceCompareService
{

}