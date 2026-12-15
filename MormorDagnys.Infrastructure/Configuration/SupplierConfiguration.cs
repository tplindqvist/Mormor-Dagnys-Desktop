using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MormorDagnys.Core.Entities;

namespace MormorDagnys.Infrastructure.Configuration;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");
        
        builder.Property(s => s.Id).HasColumnName("id");

        builder.Property(s => s.Name)
            .HasColumnName("supplier_name")
            .HasMaxLength(80)
            .IsRequired();

        builder.HasIndex(s => s.Name).IsUnique();
        
        builder.Property(s => s.ContactPerson)
            .HasColumnName("contact_person")
            .HasMaxLength(50)
            .IsRequired();
        
        builder.Property(s => s.Phone)
            .HasColumnName("phone")
            .HasMaxLength(15)
            .IsRequired();
        
        builder.Property(s => s.Email)
            .HasColumnName("email")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(s => s.AddressId)
            .HasColumnName("address_id");
        
        builder.HasOne(s => s.Address)
            .WithMany()
            .HasForeignKey(s => s.AddressId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}