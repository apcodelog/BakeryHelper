using Core.Entities;
using Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class QueryGenerator<T> where T : EntityBase
{
    public static IQueryable<T> CreateQuery(IQueryable<T> query, ISpecification<T> specification)
    {
        foreach (var predicate in specification.Predicates)
        {
            query = query.Where(predicate);
        }

        if (specification.OrderByAscending != null)
        {
            query = query.OrderBy(specification.OrderByAscending);
        }

        if (specification.OrderByDescending != null)
        {
            query = query.OrderByDescending(specification.OrderByDescending);
        }

        query = specification.Includes.Aggregate(query, (current, include) => current.Include(include));
        query = specification.ThenIncludes.Aggregate(query, (current, include) => current.Include(include));

        return query;
    }
}
