using AutoMapper;
using Codex.Infrastructure.Databases;
using Codex.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Codex.Controllers;

/// <summary>
/// Represents a controller for managing products.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class ProductController : AppBaseController
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProductController"/> class.
    /// </summary>
    /// <param name="dataContext">The data context.</param>
    /// <param name="mapper">The mapper.</param>
    public ProductController(DataContext dataContext, IMapper mapper)
        : base(dataContext, mapper)
    {

    }

    /// <summary>
    /// Retrieves a list of products.
    /// </summary>
    /// <returns>An asynchronous task that returns a collection of product list items.</returns>
    [HttpGet("~/api/products")]
    [Authorize()]
    public async Task<IEnumerable<ProductListItem>> GetProducts()
    {
        var query = DataContext.Products;
        var result = await Mapper.ProjectTo<ProductListItem>(query, null).ToArrayAsync();
        return result;
    }

    /// <summary>
    /// Retrieves a product from a specific marketplace.
    /// </summary>
    /// <param name="productId">The ID of the product to retrieve.</param>
    /// <param name="marketplaceId">The ID of the marketplace to retrieve the product from.</param>
    /// <returns>The product detail for the specified marketplace.</returns>
    [HttpGet("{productId}/marketplace/{marketplaceId}")]
    public async Task<ProductDetail> GetProductFromMarketplace(int productId, int marketplaceId)
    {
        // Retrieve the product from the database with historical price data from the specified marketplace.
        var query = await DataContext.Products
                                .Where(_ => _.Id == productId)
                                .Include(_ => _.HistoricalPrice.Where(__ => __.MarketPlaceId == marketplaceId))
                                .FirstOrDefaultAsync();

        // Map the retrieved data to a ProductDetail object.
        var result = Mapper.Map<ProductDetail>(query);

        return result;
    }
}
