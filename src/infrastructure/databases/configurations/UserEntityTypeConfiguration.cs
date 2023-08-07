using Codex.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codex.Infrastructure.Databases.Configurations;

public class UserEntityTypeConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // Table
        builder.ToTable("users");

        // Keys
        builder.HasKey(_ => _.Id);

        // Properties
        builder.Property(_ => _.Email)
               .HasMaxLength(350)
               .IsRequired()
               .IsUnicode(false);
        // Relations

        // Indexes
        builder.HasIndex(_ => _.Email).IsUnique();

        //Seed
        builder.HasData(new User { Id = 1, Email = "eduardo.lour.silva@gmail.com" });
    }
}