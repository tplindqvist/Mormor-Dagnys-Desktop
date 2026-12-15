using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MormorDagnys.Core.Entities;

namespace MormorDagnys.Infrastructure.Configuration;

public class PostalCodeConfiguration : IEntityTypeConfiguration<PostalCode>
{
    public void Configure(EntityTypeBuilder<PostalCode> builder)
    {
        builder.ToTable("postal_codes");
        
        builder.Property(p => p.Id)
            .HasColumnName("id");
        
        builder.Property(p => p.ZipCode)
            .HasColumnName("postal_code")
            .HasMaxLength(5)
            .IsFixedLength()
            .IsRequired();

        builder.Property(p => p.CityId)
            .HasColumnName("city_id");
        
        builder.HasIndex(p => p.ZipCode)
            .IsUnique();

        builder.HasOne(p => p.City)
            .WithMany()
            .HasForeignKey(p => p.CityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}