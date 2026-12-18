using Core.Entities;

namespace Core.Specifications;

public class IngredientSpecification : SpecificationBase<Ingredient>
{
    public IngredientSpecification()
    {
        AddInclude(c => c.Supplier);
        AddInclude(c => c.Unit);
    }
}
