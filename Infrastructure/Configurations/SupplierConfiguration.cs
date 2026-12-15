using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");
        
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.Name).HasColumnName("name")
            .HasMaxLength(60).IsUnicode(false).IsRequired();
        builder.Property(c => c.ContactInfoId).HasColumnName("contact_id");
        builder.Property(c => c.AddressId).HasColumnName("address_id");
        
        builder.HasIndex(c => c.Name).IsUnique();
        
        builder
            .HasOne(s => s.ContactInfo)
            .WithOne()
            .HasForeignKey<Supplier>(f => f.ContactInfoId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasOne(s => s.Address)
            .WithOne()
            .HasForeignKey<Supplier>(f => f.AddressId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

    }
}
