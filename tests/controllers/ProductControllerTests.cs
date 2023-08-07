using Codex.Infrastructure.Databases;
using Codex.Entities;
using Codex.Models;
using Codex.Profiles;
using Codex.Controllers;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using Moq;

namespace Codex.Tests.Controllers;

public class ProductControllerTests
{
    [Fact]
    public async Task GetProducts_ReturnsOkResultWithProductList()
    {
        // Arrange
        var dbContextOptions = new DbContextOptionsBuilder<DataContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;

        var mapperConfig = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ProductProfile>(); // Replace with your actual mapping profile
        });
        var mapper = mapperConfig.CreateMapper();

        using (var dbContext = new DataContext(dbContextOptions))
        {

            dbContext.Products.Add(new Product { Id = 1, Title = "Product 1" });
            dbContext.Products.Add(new Product { Id = 2, Title = "Product 2" });
            dbContext.SaveChanges();
        }

        // var mockLogger = new Mock<ILogger<ProductController>>();
        var controller = new ProductController(new DataContext(dbContextOptions), mapper);

        // Act
        var result = await controller.GetProducts();

        // Assert
        // var okResult = Assert.IsType<OkObjectResult>(result);
        var productList = Assert.IsAssignableFrom<IEnumerable<ProductListItem>>(result);

        Assert.Collection(productList,
            product => Assert.Equal("Product 1", product.Title),
            product => Assert.Equal("Product 2", product.Title));
    }
}