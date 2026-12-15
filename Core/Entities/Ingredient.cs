using System;

namespace Core.Entities;

public class Ingredient : EntityBase
{
    public required string ItemNumber { get; set; }
    public required string Name { get; set; }
    public float Price { get; set; }
    public int? SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public float CurrentQuantity { get; set; }
    public float OrderTriggerQuantity { get; set; }
    public int UnitId { get; set; }
    public Unit Unit { get; set; } = null!;
}
