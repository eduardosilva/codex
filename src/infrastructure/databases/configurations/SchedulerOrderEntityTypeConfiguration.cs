using Codex.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codex.Infrastructure.Databases.Configurations;

public class ScheduledOrderEntityTypeConfiguration : IEntityTypeConfiguration<ScheduledOrder>
{
    public void Configure(EntityTypeBuilder<ScheduledOrder> builder)
    {
        // Table
        builder.ToTable("scheduled-orders");

        // Keys
        builder.HasKey(_ => _.Id);

        // Properties
        builder.Property(_ => _.BaseDate)
               .IsRequired();

        // Relations
        builder.HasOne(_ => _.Basket)
                .WithOne()
                .HasForeignKey<Basket>(_ => _.ScheduledOrderId);

        // Indexes
        builder.HasIndex(_ => _.BaseDate);

        // Seed
        builder.HasData(new { Id = 1, UserId = 1, SchedulerType = SchedulerType.Monthly, BaseDate = DateTime.UtcNow.Date });
    }
}