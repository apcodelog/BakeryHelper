using System;
using Core.Entities;

namespace Client.DTOs;

public class IngredientCardDto
{
    public int Id { get; set; }
    public required string ItemNumber { get; set; }
    public required string ProductName { get; set; }
    public required string Price { get; set; }
    public required string CurrentQuantity { get; set; }
    public required string OrderTriggerQuantity { get; set; }
    public required UnitDropdownListDto Unit { get; set; }
    public required SupplierFilterDto Supplier { get; set; }
}
