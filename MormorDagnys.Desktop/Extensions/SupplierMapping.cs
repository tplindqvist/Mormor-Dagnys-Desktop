using MormorDagnys.Core.Entities;
using MormorDagnys.Desktop.DTOs;

namespace MormorDagnys.Desktop.Extensions;

public static class SupplierMapping
{
    public static SupplierListDto MapToListDto(this Supplier supplier)
    {
        return new SupplierListDto
        {
            Id = supplier.Id,
            Name = supplier.Name,
            ContactPerson = supplier.ContactPerson,
            Phone = supplier.Phone,
            Email = supplier.Email
        };
    }
}