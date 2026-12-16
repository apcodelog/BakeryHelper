using Core.Entities;

namespace Infrastructure.Interfaces;

public interface IGenericRepository<T> where T : EntityBase
{
    void Add(T entity);
    void Delete(T entity);
    Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec);
    Task<T?> FindByIdAsync(int id);
    void Update(T entity);
    Task<bool> SaveAllAsync();
}
