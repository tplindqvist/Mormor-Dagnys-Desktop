namespace MormorDagnys.Core.Entities;

public class PostalCode : BaseEntity
{
    public int CityId { get; set; }
    public required string ZipCode { get; set; }
    public City? City { get; set; }
}