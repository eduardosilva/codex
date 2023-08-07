using Codex.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codex.Infrastructure.Databases.Configurations;

public class MarketProductHistoryEntityTypeConfiguration : IEntityTypeConfiguration<MarketProductHistory>
{
    public void Configure(EntityTypeBuilder<MarketProductHistory> builder)
    {
        // Table
        builder.ToTable("market-products-history");

        // Keys
        builder.HasKey(_ => new { _.MarketPlaceId, _.ProductId, _.CreateDate });

        // Properties
        builder.Property(_ => _.CreateDate)
                .IsRequired();

        // Relations

        // Indexes

        // Seed
    }
}
