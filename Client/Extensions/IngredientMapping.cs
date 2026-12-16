using System;
using Client.DTOs;
using Core.Entities;

namespace Client.Extensions;

public static class IngredientMapping
{
    public static IngredientListDto MapToList(this Ingredient i)
    {
        return new IngredientListDto()
        {
            Id = i.Id,
            ItemNumber = i.ItemNumber,
            ProductName = i.Name,
            Supplier = i.Supplier?.Name ?? "Saknas",
            CurrentQuantity = $"{i.CurrentQuantity} {i.Unit.Name}",
            Status = i.CurrentQuantity <= i.OrderTriggerQuantity ? "Bör beställas" : "I lager"
        };
    }

    public static IngredientCardDto MapToCard(this Ingredient i)
    {
        return new IngredientCardDto()
        {
            Id = i.Id,
            ItemNumber = i.ItemNumber,
            ProductName = i.Name,
            Price = i.Price.ToString(),
            CurrentQuantity = i.CurrentQuantity.ToString(),
            OrderTriggerQuantity = i.OrderTriggerQuantity.ToString(),
            QuantityUnit = i.Unit.Name,
            Supplier = i.Supplier?.Name ?? ""
        };
    }
}
