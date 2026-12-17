using System;

namespace Core.Entities;

public class Unit : EntityBase
{
    public required string Name { get; set; }

    public override string ToString()
    {
        return Name;
    }
}
