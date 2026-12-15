using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("cities");

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Name).HasColumnName("name")
            .HasMaxLength(60).IsUnicode(false).IsRequired();
        
        builder.HasIndex(c => c.Name).IsUnique();

        builder
            .HasMany(c => c.PostalCodes)
            .WithOne(p => p.City)
            .HasForeignKey(f => f.CityId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
