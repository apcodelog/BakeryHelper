using Core.Entities;

namespace Core.Specifications;

public class SupplierSpecification : SpecificationBase<Supplier>
{
    public SupplierSpecification()
    {
        AddInclude("ContactInfo");
        AddInclude("Address.PostalCode.City.Country");
    }
}
