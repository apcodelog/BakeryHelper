using System;

namespace Core.Entities;

public class Address : EntityBase
{
    public required string AddressLine { get; set; }
    public int PostalCodeId { get; set; }
    public PostalCode PostalCode { get; set; } = null!;
    public Supplier Supplier = null!;
}
