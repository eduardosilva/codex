using Codex.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codex.Infrastructure.Databases.Configurations;

public class BasketItemEntityTypeConfiguration : IEntityTypeConfiguration<BasketItem>
{
    public void Configure(EntityTypeBuilder<BasketItem> builder)
    {
        // Table
        builder.ToTable("basket-items");

        // Keys
        builder.HasKey(_ => new { _.BasketId, _.MarketPlaceId, _.ProductId });

        // Properties

        // Relations
        builder.HasOne(_ => _.Basket)
               .WithMany(_ => _.Items)
               .HasForeignKey(_ => _.BasketId);

        builder.HasOne(_ => _.Product)
               .WithMany()
               .HasForeignKey(_ => new { _.MarketPlaceId, _.ProductId });

        // Index

        // Seed
    }
}
