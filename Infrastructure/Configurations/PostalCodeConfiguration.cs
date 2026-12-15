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
        
        builder.HasIndex(c => c.Code).IsUnique();

        builder
            .HasMany(p => p.Addresses)
            .WithOne(a => a.PostalCode)
            .HasForeignKey(f => f.PostalCodeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
