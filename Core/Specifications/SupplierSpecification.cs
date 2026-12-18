using Core.Entities;

namespace Core.Specifications;

public class SupplierSpecification : SpecificationBase<Supplier>
{
    public SupplierSpecification(string? searchValue)
    {
        AddPredicate(c => string.IsNullOrWhiteSpace(searchValue) || c.Name.ToLower().Contains(searchValue.Trim().ToLower()));
        AddOrderByAscending(c => c.Name);
        AddInclude("ContactInfo");
        AddInclude("Address.PostalCode.City.Country");
    }
}
