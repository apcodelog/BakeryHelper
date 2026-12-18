using System.Linq.Expressions;

namespace Core.Interfaces;

public interface ISpecification<T>
{
    List<Expression<Func<T, bool>>> Predicates { get; }
    Expression<Func<T, object>>? OrderByAscending { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }
    List<Expression<Func<T, object>>> Includes { get; }
    List<string> ThenIncludes { get; }
}