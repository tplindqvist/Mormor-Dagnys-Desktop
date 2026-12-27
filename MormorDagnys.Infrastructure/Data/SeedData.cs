using System.Text.Encodings.Web;
using System.Text.Json;
using MormorDagnys.Core.Entities;

namespace MormorDagnys.Infrastructure.Data;

public static class SeedData
{
    public static void AddData(MormorDagnysDbContext context)
    {
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        
        var testDataFolder = Path.Combine(AppContext.BaseDirectory, "Data", "TestData");

        if (!context.Cities.Any())
        {
            var cityData = File.ReadAllText(Path.Combine(testDataFolder, "cities.json"));
            var cities = JsonSerializer.Deserialize<List<City>>(cityData, jsonOptions);

            if (cities == null) return;

            context.Cities.AddRange(cities);
            context.SaveChanges();
        }

        if (!context.PostalCodes.Any())
        {
            var postalCodeData = File.ReadAllText(Path.Combine(testDataFolder, "postalCodes.json"));
            var postalCodes = JsonSerializer.Deserialize<List<PostalCode>>(postalCodeData, jsonOptions);

            if (postalCodes == null) return;

            context.PostalCodes.AddRange(postalCodes);
            context.SaveChanges();
        }

        if (!context.Addresses.Any())
        {
            var addressData = File.ReadAllText(Path.Combine(testDataFolder, "addresses.json"));
            var addresses = JsonSerializer.Deserialize<List<Address>>(addressData, jsonOptions);

            if (addresses == null) return;

            context.Addresses.AddRange(addresses);
            context.SaveChanges();
        }

        if (!context.Suppliers.Any())
        {
            var supplierData = File.ReadAllText(Path.Combine(testDataFolder, "suppliers.json"));
            var suppliers = JsonSerializer.Deserialize<List<Supplier>>(supplierData, jsonOptions);

            if (suppliers == null) return;

            context.Suppliers.AddRange(suppliers);
            context.SaveChanges();
        }

        if (!context.Ingredients.Any())
        {
            var ingredientData = File.ReadAllText(Path.Combine(testDataFolder, "ingredients.json"));
            var ingredients = JsonSerializer.Deserialize<List<Ingredient>>(ingredientData, jsonOptions);

            if (ingredients == null) return;

            context.Ingredients.AddRange(ingredients);
            context.SaveChanges();
        }
    }
}