
using Codex.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codex.Infrastructure.Databases.Configurations;

public class MarketPlaceEntityTypeConfiguration : IEntityTypeConfiguration<MarketPlace>
{
    public void Configure(EntityTypeBuilder<MarketPlace> builder)
    {
        // Table
        builder.ToTable("market-places");

        // Keys
        builder.HasKey(_ => _.Id);

        // Properties
        builder.Property(_ => _.Name)
               .HasMaxLength(150)
               .IsRequired()
               .IsUnicode(false);

        // Relations
        builder.HasMany(_ => _.Products)
                .WithOne(_ => _.MarketPlace)
                .HasForeignKey(_ => _.MarketPlaceId);

        // Indexes
        builder.HasIndex(_ => _.Name)
               .IsUnique();

        // Seed
        var marketPlaces = Seed.Data.Select(_ => new { _.Id, _.Name });
        builder.HasData(marketPlaces);
    }
}
