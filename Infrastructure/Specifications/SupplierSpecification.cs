using System;
using Core.Entities;

namespace Infrastructure.Specifications;

public class SupplierSpecification : SpecificationBase<Supplier>
{
    public SupplierSpecification()
    {
        AddInclude("ContactInfo");
        AddInclude("Address.PostalCode.City.Country");
    }
}
