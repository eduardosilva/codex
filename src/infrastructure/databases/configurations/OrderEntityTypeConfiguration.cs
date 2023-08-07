using Codex.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codex.Infrastructure.Databases.Configurations;

public class OrderEntityTypeConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        // Table
        builder.ToTable("orders");

        // Keys
        builder.HasKey(_ => _.Id);

        // Properties
        builder.Property(_ => _.CreateDate)
               .IsRequired();

        // Relations

        // Indexes
        builder.HasIndex(_ => _.CreateDate);

        //Seed
    }
}