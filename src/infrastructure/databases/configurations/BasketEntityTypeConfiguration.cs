using Codex.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codex.Infrastructure.Databases.Configurations;

public class BasketEntityTypeConfiguration : IEntityTypeConfiguration<Basket>
{
    public void Configure(EntityTypeBuilder<Basket> builder)
    {
        // Table
        builder.ToTable("baskets");

        // Keys
        builder.HasKey(_ => _.Id);

        // Properties

        // Relations

        // Indexes

        //Seed
    }
}
