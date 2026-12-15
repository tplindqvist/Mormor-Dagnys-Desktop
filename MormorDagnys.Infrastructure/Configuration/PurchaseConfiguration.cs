using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MormorDagnys.Core.Entities;

namespace MormorDagnys.Infrastructure.Configuration;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("purchases");

        builder.Property(pu => pu.Id)
            .HasColumnName("id");
        
        builder.Property(pu => pu.IngredientId)
            .HasColumnName("ingredient_id");

        builder.Property(pu => pu.Quantity)
            .HasColumnName("quantity")
            .HasPrecision(18, 2);

        builder.Property(pu => pu.PurchaseDate)
            .HasColumnName("purchase_date");
        
        builder.HasOne(pu => pu.Ingredient)
            .WithMany()
            .HasForeignKey(pu => pu.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}