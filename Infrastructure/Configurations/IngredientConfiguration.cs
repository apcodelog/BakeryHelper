using System;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("ingredients");
        
        builder.Property(c => c.Id).HasColumnName("id");
        
        builder.Property(c => c.Name).HasColumnName("itemnumber")
            .HasMaxLength(30).IsUnicode(false).IsRequired();
        builder.Property(c => c.Name).HasColumnName("name")
            .HasMaxLength(60).IsUnicode(false).IsRequired();
        builder.Property(c => c.Price).HasColumnName("price")
            .HasPrecision(18,2);
        builder.Property(c => c.CurrentQuantity).HasColumnName("currentquantity")
            .HasPrecision(18,3);
        builder.Property(c => c.OrderTriggerQuantity).HasColumnName("ordertriggerquantity")
            .HasPrecision(18,3);
        builder.Property(c => c.SupplierId).HasColumnName("supplier_id");
        builder.Property(c => c.UnitId).HasColumnName("unit_id");

        builder.HasIndex(c => c.ItemNumber).IsUnique();

        builder
            .HasOne(c => c.Supplier)
            .WithMany()
            .HasForeignKey(c => c.SupplierId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);

        builder
            .HasOne(c => c.Unit)
            .WithMany()
            .HasForeignKey(c => c.UnitId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
