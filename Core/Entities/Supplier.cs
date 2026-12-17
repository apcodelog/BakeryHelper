using System;

namespace Core.Entities;

public class Supplier : EntityBase
{
    public required string Name { get; set; }
    public int ContactInfoId { get; set; }
    public ContactInfo ContactInfo { get; set; } = null!;
    public int AddressId { get; set; }
    public Address Address { get; set; } = null!;

    public override string ToString()
    {
        return Name;
    }
}
