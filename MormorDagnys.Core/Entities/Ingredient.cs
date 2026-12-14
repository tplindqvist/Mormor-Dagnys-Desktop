namespace MormorDagnys.Core.Entities;

public class Ingredient : BaseEntity
{
    public int? SupplierId { get; set; }
    public required string Name { get; set; }
    public required string Sku { get; set; }
    public decimal KgPrice { get; set; }
    public decimal Stock { get; set; }
    public Supplier? Supplier { get; set; }
}