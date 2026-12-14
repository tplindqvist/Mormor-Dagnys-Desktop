namespace MormorDagnys.Core.Entities;

public class Purchase : BaseEntity
{
    public int IngredientId { get; set; }
    public decimal Quantity { get; set; }
    public DateOnly PurchaseDate { get; set; }
    public Ingredient? Ingredient { get; set; }
}