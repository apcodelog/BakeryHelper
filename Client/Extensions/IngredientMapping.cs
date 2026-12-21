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
            CurrentQuantity = $"{i.CurrentQuantity:0.###} {i.Unit.Name}",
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
            CurrentQuantity = i.CurrentQuantity.ToString("0.###"),
            OrderTriggerQuantity = i.OrderTriggerQuantity.ToString("0.###"),
            Unit = i.Unit.MapToDropdownList(),
            Supplier = i.Supplier != null ? i.Supplier.MapToFilter() : new SupplierFilterDto()
            {
                Id = null,
                Name = "Leverantör saknas",
                FilterType = Enums.SupplierFilterTypeEnum.ShowOnlyAllUnassigned
            }
        };
    }
}
