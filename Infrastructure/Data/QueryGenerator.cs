using Core.Entities;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class QueryGenerator<T> where T : EntityBase
{
    public static IQueryable<T> CreateQuery(IQueryable<T> predicate, ISpecification<T> specification)
    {
        if (specification.Predicate != null)
        {
            predicate = predicate.Where(specification.Predicate);
        }

        if (specification.OrderByAscending != null)
        {
            predicate = predicate.OrderBy(specification.OrderByAscending);
        }

        if (specification.OrderByDescending != null)
        {
            predicate = predicate.OrderByDescending(specification.OrderByDescending);
        }

        predicate = specification.Includes.Aggregate(predicate, (current, include) => current.Include(include));
        predicate = specification.ThenIncludes.Aggregate(predicate, (current, include) => current.Include(include));

        return predicate;
    }
}
