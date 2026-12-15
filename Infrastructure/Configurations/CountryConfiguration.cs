using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("countries");

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Name).HasColumnName("name")
            .HasMaxLength(60).IsUnicode(false).IsRequired();
        
        builder.HasIndex(c => c.Name).IsUnique();

        builder
            .HasMany(c => c.Cities)
            .WithOne(c => c.Country)
            .HasForeignKey(f => f.CountryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
