using System;

namespace Client.DTOs;

public class IngredientListDto
{
    public int Id { get; set; }
    public required string ItemNumber { get; set; }
    public required string ProductName { get; set; }
    public required string Supplier { get; set; }
    public required string CurrentQuantity { get; set; }
    public required string Status { get; set; }
}
