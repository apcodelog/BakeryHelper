using System.Linq.Expressions;
using Core.Entities;

namespace Core.Specifications;

public class IngredientSpecification : SpecificationBase<Ingredient>
{
    public IngredientSpecification(string? searchValue, int? supplierId, bool unassignedOnly)
    {
        if (!string.IsNullOrWhiteSpace(searchValue))
            AddPredicate(c => string.IsNullOrWhiteSpace(searchValue) || c.Name.ToLower().Contains(searchValue.Trim().ToLower()));

        if (unassignedOnly)
            AddPredicate(c => c.Supplier == null);
        else if (supplierId.HasValue)
            AddPredicate(c => c.SupplierId == supplierId.Value);

        AddOrderByAscending(c => c.Name);
        AddInclude(c => c.Supplier);
        AddInclude(c => c.Unit);
    }
}
