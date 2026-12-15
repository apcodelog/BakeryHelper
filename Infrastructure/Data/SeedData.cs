using System;
using System.Text.Encodings.Web;
using System.Text.Json;
using Core.Entities;

namespace Infrastructure.Data;

public class SeedData
{
    private static JsonSerializerOptions jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
    public static void AddData(BakeryDbContext context)
    {
        if (!context.Units.Any() && TryFindData<Unit>("units", out var units))
        {
            context.Units.AddRange(units!);
            context.SaveChanges();
        }

        if (!context.Contacts.Any() && TryFindData<ContactInfo>("contacts", out var contacts))
        {
            context.Contacts.AddRange(contacts!);
            context.SaveChanges();
        }
 
        { // Address related        
            if (!context.Countries.Any() && TryFindData<Country>("countries", out var countries))
            {
                context.Countries.AddRange(countries!);
                context.SaveChanges();
            }

            if (!context.Cities.Any() && TryFindData<City>("cities", out var cities))
            {
                context.Cities.AddRange(cities!);
                context.SaveChanges();
            }

            if (!context.PostalCodes.Any() && TryFindData<PostalCode>("postalCodes", out var postalCodes))
            {
                context.PostalCodes.AddRange(postalCodes!);
                context.SaveChanges();
            }

            if (!context.Addresses.Any() && TryFindData<Address>("addresses", out var addresses))
            {
                context.Addresses.AddRange(addresses!);
                context.SaveChanges();
            }
        }

        if (!context.Suppliers.Any() && TryFindData<Supplier>("suppliers", out var suppliers))
        {
            context.Suppliers.AddRange(suppliers!);
            context.SaveChanges();
        }

        if (!context.Ingredients.Any() && TryFindData<Ingredient>("ingredients", out var ingredients))
        {
            context.Ingredients.AddRange(ingredients!);
            context.SaveChanges();
        }
    }

    private static bool TryFindData<T>(string fileName, out List<T>? data)
    {
        var jsonData = File.ReadAllText($"../Infrastructure/Data/TestData/{fileName}.json");
        data = JsonSerializer.Deserialize<List<T>>(jsonData, jsonOptions);

        if (data == null)
            throw new Exception("Failed to get data from file name: " + fileName);
        
        return data != null;
    }
}
