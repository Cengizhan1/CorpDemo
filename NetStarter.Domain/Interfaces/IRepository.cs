using System.Linq.Expressions;
using NetStarter.Domain.Common;

namespace NetStarter.Domain.Interfaces;

public interface IRepository<T, TKey> where T : BaseEntity<TKey>
{
    Task<T?> GetByIdAsync(TKey id);
    Task<List<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(TKey id);
    Task HardDeleteAsync(TKey id);
    Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> Query();
    Task<int> SaveChangesAsync();
}

public interface IRepository<T> : IRepository<T, Guid> where T : BaseEntity { }
