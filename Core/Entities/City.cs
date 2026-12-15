using System;

namespace Core.Entities;

public class City : EntityBase
{
    public required string Name { get; set; }
    public int CountryId { get; set; }
    public Country Country { get; set; } = null!;
    public List<PostalCode> PostalCodes { get; set; } = [];
}
