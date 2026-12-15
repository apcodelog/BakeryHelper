using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ContactInfoConfiguration : IEntityTypeConfiguration<ContactInfo>
{
    public void Configure(EntityTypeBuilder<ContactInfo> builder)
    {
        builder.ToTable("contacts");
        
        builder.Property(c => c.Id).HasColumnName("id");
        builder.Property(c => c.FirstName).HasColumnName("firstname")
            .HasMaxLength(30).IsUnicode(false).IsRequired();
        builder.Property(c => c.LastName).HasColumnName("lastname")
            .HasMaxLength(40).IsUnicode(false).IsRequired();
        builder.Property(c => c.Email).HasColumnName("email")
            .HasMaxLength(128).IsUnicode(false).IsRequired();
        builder.Property(c => c.Phone).HasColumnName("phone")
            .HasMaxLength(20).IsUnicode(false).IsRequired();
        
        builder.HasIndex(c => c.Email).IsUnique();        
    }
}
