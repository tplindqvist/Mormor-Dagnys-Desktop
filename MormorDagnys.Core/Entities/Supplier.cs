namespace MormorDagnys.Core.Entities;

public class Supplier : BaseEntity
{
    public int AddressId { get; set; }
    public required string Name { get; set; }
    public required string ContactPerson { get; set; }
    public required string Phone { get; set; }
    public required string Email { get; set; }
    public Address? Address { get; set; }
    public List<Ingredient> Ingredients { get; set; } = [];
}