using System.Linq.Expressions;

namespace Nippo2.Data.Repositories;

public interface IStandardRepository<T>
    where T : class
{
    Task<T?> GetByIdAsync(Guid id);

    Task<IEnumerable<T>> GetAllAsync();

    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);

    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);

    Task<T> AddAsync(T entity);

    Task AddRangeAsync(IEnumerable<T> entities);

    Task<T> UpdateAsync(T entity);

    Task UpdateRangeAsync(IEnumerable<T> entities);

    Task RemoveAsync(T entity);

    Task RemoveRangeAsync(IEnumerable<T> entities);
}
