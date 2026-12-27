using System.Collections.Generic;
using System.Linq;
using MormorDagnys.Core.Entities;
using MormorDagnys.Desktop.DTOs;

namespace MormorDagnys.Desktop.Extensions;

public static class IngredientMapping
{
    public static IngredientListDto MapToListDto(this Ingredient ingredient, IReadOnlyList<Supplier> suppliers)
    {
        var supplier = suppliers.FirstOrDefault(s => s.Id == ingredient.SupplierId);

        var supplierName = "Saknas";
        if (supplier != null)
        {
            supplierName = supplier.Name;
        }

        return new IngredientListDto
        {
            Id = ingredient.Id,
            Name = ingredient.Name,
            Sku = ingredient.Sku,
            KgPrice = ingredient.KgPrice,
            Stock = ingredient.Stock,
            SupplierId = ingredient.SupplierId,
            SupplierName = supplierName
        };
    }
}