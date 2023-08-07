using AutoMapper;
using Codex.Entities;
using Codex.Models;

namespace Codex.Profiles;

/// <summary>
/// AutoMapper profile for mapping between Product and ProductListItem.
/// </summary>
public class ProductProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductProfile"/> class.
    /// </summary>
    public ProductProfile()
    {
        CreateMap<Product, ProductListItem>()
            .ForMember(_ => _.Prices, _ => _.MapFrom(e => e.Markets));

        CreateMap<MarketProduct, ProductListItem.MarketPrice>()
            .ForMember(_ => _.Name, _ => _.MapFrom(e => e.MarketPlace.Name))
            .ForMember(_ => _.Price, _ => _.MapFrom(e => e.Price));

        CreateMap<Product, ProductDetail>()
            .ForMember(_ => _.Prices, _ => _.MapFrom(e => e.HistoricalPrice));
        
        CreateMap<MarketProductHistory, ProductDetail.ProductPriceHistory>()
            .ForMember(_ => _.Date, _ => _.MapFrom(e => e.CreateDate));
    }
}