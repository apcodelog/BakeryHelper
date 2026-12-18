using System.Linq.Expressions;
using Core.Interfaces;

namespace Core.Specifications;

public class SpecificationBase<T>() : ISpecification<T>
{
    public List<Expression<Func<T, bool>>> Predicates { get; } = [];

    public Expression<Func<T, object>>? OrderByAscending { get; private set; }

    public Expression<Func<T, object>>? OrderByDescending { get; private set; }

    public List<Expression<Func<T, object>>> Includes { get; } = [];

    public List<string> ThenIncludes { get; } = [];

    protected void AddPredicate(Expression<Func<T, bool>> predicate)
    {
        Predicates.Add(predicate);
    }

    protected void AddInclude(Expression<Func<T, object>> expression)
    {
        Includes.Add(expression);
    }

    protected void AddInclude(string expression)
    {
        ThenIncludes.Add(expression);
    }

    protected void AddOrderByAscending(Expression<Func<T, object>> expression)
    {
        OrderByAscending = expression;
    }

    protected void AddOrderByDescending(Expression<Func<T, object>> expression)
    {
        OrderByDescending = expression;
    }
}
