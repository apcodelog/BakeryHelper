using System;

namespace Client.DTOs;

public class IngredientCardDto : BaseDto
{
    public required string ItemNumber { get; set; }
    public required string ProductName { get; set; }
    public required string Price { get; set; }
    public required string CurrentQuantity { get; set; }
    public required string OrderTriggerQuantity { get; set; }
    public required string QuantityUnit { get; set; }
    public required string Supplier { get; set; }
}
