using Codex.Entities;

namespace Codex.Infrastructure.Databases;

public static class Seed
{
    public static readonly Product Sabonete = new Product
    {
        Id = 1,
        Title = "Natura Sabonete em Barra Puro Vegetal Ameixa e Flor de Baunilha Tododia - 5un de 90g"
    };
    public static readonly MarketPlace Amazon = new MarketPlace
    {
        Id = 1,
        Name = "Amazon",
        Products = new List<MarketProduct>
            {
                new MarketProduct { MarketPlaceId = 1, Product = Sabonete, Link = "https://www.amazon.com.br/Natura-Sabonete-Vegetal-Baunilha-Tododia/dp/B0979M79M1/ref=sr_1_1?keywords=sabonete+natura+todo+dia&qid=1691507034&sprefix=sabonete+natura+to%2Caps%2C282&sr=8-1"}
            }
    };

    public static readonly MarketPlace Magalu = new MarketPlace
    {
        Id = 2,
        Name = "Magalu",
        Products = new List<MarketProduct>
            {
                new MarketProduct { MarketPlaceId = 2, Product = Sabonete, Link = "https://www.magazineluiza.com.br/sabonete-em-barra-puro-vegetal-tododia-ameixa-e-flor-de-baunilha-5-un-de-90-g-cada-natura/p/hj6kh04b1f/me/saeb/?seller_id=janjanvariedades"}
            }
    };
    public static readonly IReadOnlyList<MarketPlace> Data = new List<MarketPlace> { Amazon, Magalu };

}