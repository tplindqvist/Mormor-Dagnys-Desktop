using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MormorDagnys.Core.Entities;

namespace MormorDagnys.Infrastructure.Configuration;

public class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ToTable("ingredients");

        builder.Property(i => i.Id)
            .HasColumnName("id");
        
        builder.Property(i => i.Name)
            .HasColumnName("ingredient_name")
            .HasMaxLength(80)
            .IsRequired();
        
        builder.Property(i => i.Sku)
            .HasColumnName("sku")
            .HasMaxLength(50)
            .IsRequired();
        
        builder.HasIndex(i => i.Sku)
            .IsUnique();

        builder.Property(i => i.KgPrice)
            .HasColumnName("kg_price")
            .HasPrecision(18, 2);
        
        builder.Property(i => i.Stock)
            .HasColumnName("stock")
            .HasPrecision(18, 2);

        builder.Property(i => i.SupplierId)
            .HasColumnName("supplier_id");
        
        builder.HasOne(i => i.Supplier)
            .WithMany(s => s.Ingredients)
            .HasForeignKey(i => i.SupplierId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}