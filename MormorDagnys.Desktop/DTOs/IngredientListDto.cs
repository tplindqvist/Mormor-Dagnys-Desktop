namespace MormorDagnys.Desktop.DTOs;

public class IngredientListDto
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Sku { get; set; }
    public decimal KgPrice { get; set; }
    public decimal Stock { get; set; }
    public int? SupplierId { get; set; }
    public required string SupplierName { get; set; }
}