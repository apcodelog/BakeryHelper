using System;

namespace Core.Entities;

public class Country : EntityBase
{
    public required string Name { get; set; }
    public List<City> Cities { get; set; } = [];
}
