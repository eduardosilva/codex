
using Codex.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codex.Infrastructure.Databases.Configurations;

public class MarketProductEntityTypeConfiguration : IEntityTypeConfiguration<MarketProduct>
{
       public void Configure(EntityTypeBuilder<MarketProduct> builder)
       {
              // Table
              builder.ToTable("market-products");

              // Keys
              builder.HasKey(_ => new { _.MarketPlaceId, _.ProductId });

              // Properties
              builder.Property(_ => _.Link).HasMaxLength(2048).IsRequired();
              builder.Property(_ => _.CreateDate);

              // Relations
              builder.HasOne(_ => _.MarketPlace)
                     .WithMany(_ => _.Products)
                     .HasForeignKey(_ => _.MarketPlaceId)
                     .IsRequired();

              builder.HasOne(_ => _.Product)
                     .WithMany(_ => _.Markets)
                     .HasForeignKey(_ => _.ProductId)
                     .IsRequired();

              builder.HasMany(_ => _.PriceHistories)
                     .WithOne()
                     .HasForeignKey(_ => new { _.MarketPlaceId, _.ProductId });


              // Indexes
              builder.HasIndex(_ => _.Price);

              // Seed
              var marketProducts = Seed.Data.SelectMany(_ => _.Products).Select(_ => new { _.MarketPlaceId, ProductId = _.Product.Id, _.Link, CreateDate = DateTime.UtcNow});
              builder.HasData(marketProducts);
       }
}
