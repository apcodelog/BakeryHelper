using System.Linq.Expressions;
using Infrastructure.Interfaces;

namespace Infrastructure.Specifications;

public class SpecificationBase<T>(Expression<Func<T, bool>>? predicate) : ISpecification<T>
{
    public SpecificationBase() : this(null) { }

    public Expression<Func<T, bool>>? Predicate => predicate;

    public Expression<Func<T, object>>? OrderByAscending { get; private set; }

    public Expression<Func<T, object>>? OrderByDescending { get; private set; }

    public List<Expression<Func<T, object>>> Includes { get; } = [];

    public List<string> ThenIncludes { get; } = [];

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
