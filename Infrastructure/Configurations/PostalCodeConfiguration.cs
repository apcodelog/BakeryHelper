using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class PostalCodeConfiguration : IEntityTypeConfiguration<PostalCode>
{
    public void Configure(EntityTypeBuilder<PostalCode> builder)
    {
        builder.ToTable("postalcodes");

        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Code).HasColumnName("postalcode")
            .HasMaxLength(10).IsUnicode(false).IsRequired();
        builder.Property(c => c.CityId).HasColumnName("city_id");
        
        builder.HasIndex(c => new { c.Code, c.CityId }).IsUnique();

        builder
            .HasOne(p => p.City)
            .WithMany()
            .HasForeignKey(p => p.CityId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
