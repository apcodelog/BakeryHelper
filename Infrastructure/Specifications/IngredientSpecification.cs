using System;
using Core.Entities;

namespace Infrastructure.Specifications;

public class IngredientSpecification : SpecificationBase<Ingredient>
{
    public IngredientSpecification()
    {
        AddInclude(c => c.Supplier);
        AddInclude(c => c.Unit);
    }
}
