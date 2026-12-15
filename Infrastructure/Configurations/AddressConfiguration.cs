using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("addresses");
        
        builder.Property(a => a.Id).HasColumnName("id");
        builder.Property(a => a.AddressLine).HasColumnName("addressline")
            .HasMaxLength(60).IsUnicode(false).IsRequired();
        builder.Property(a => a.PostalCodeId).HasColumnName("postalcode_id");

        builder
            .HasOne(a => a.PostalCode)
            .WithMany()
            .HasForeignKey(a => a.PostalCodeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
