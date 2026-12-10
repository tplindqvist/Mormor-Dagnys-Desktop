namespace MormorDagnys.Core.Entities;

public class Address : BaseEntity
{
    public int PostalCodeId { get; set; }
    public required string AddressLine { get; set; }
    public PostalCode? PostalCode { get; set; }
}