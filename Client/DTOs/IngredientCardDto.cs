using System;

namespace Client.DTOs;

public class IngredientCardDto : BaseDto
{
    public required string ItemNumber { get; set; }
}
