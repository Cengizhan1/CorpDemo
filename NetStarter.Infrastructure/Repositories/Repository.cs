using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NetStarter.Domain.Common;
using NetStarter.Domain.Interfaces;
using NetStarter.Infrastructure.Context;

namespace NetStarter.Infrastructure.Repositories;

public class Repository<T, TKey> : IRepository<T, TKey> where T : BaseEntity<TKey>
{
    protected readonly AppDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(AppDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(TKey id)
        => await _dbSet.FindAsync(id);

    public async Task<List<T>> GetAllAsync()
        => await _dbSet.ToListAsync();

    public async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        return entity;
    }

    public Task UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(TKey id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is not null)
        {
            entity.IsDeleted = true;
            _dbSet.Update(entity);
        }
    }

    public async Task HardDeleteAsync(TKey id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is not null)
        {
            _dbSet.Remove(entity);
        }
    }

    public async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _dbSet.Where(predicate).ToListAsync();

    public IQueryable<T> Query()
        => _dbSet.AsQueryable();

    public async Task<int> SaveChangesAsync()
        => await _context.SaveChangesAsync();
}

public class Repository<T> : Repository<T, Guid>, IRepository<T> where T : BaseEntity
{
    public Repository(AppDbContext context) : base(context) { }
}
