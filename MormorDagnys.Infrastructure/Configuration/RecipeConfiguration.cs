using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MormorDagnys.Core.Entities;

namespace MormorDagnys.Infrastructure.Configuration;

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("recipes");
        
        builder.HasKey(r => new { r.ProductId, r.IngredientId });

        builder.Property(r => r.ProductId)
            .HasColumnName("product_id");
        
        builder.Property(r => r.IngredientId)
            .HasColumnName("ingredient_id");

        builder.Property(r => r.Quantity)
            .HasColumnName("quantity")
            .HasPrecision(18, 2);
        
        builder.HasOne(r => r.Product)
            .WithMany()
            .HasForeignKey(r => r.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(r => r.Ingredient)
            .WithMany()
            .HasForeignKey(r => r.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}