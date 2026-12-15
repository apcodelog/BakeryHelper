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
