using System;

namespace Client.DTOs;

public class IngredientListDto : BaseDto
{
    public required string ItemNumber { get; set; }
    public required string ProductName { get; set; }
    public required string Supplier { get; set; }
    public required string CurrentQuantity { get; set; }
    public required string Status { get; set; }
}
