using System.Linq.Expressions;

namespace Szeits.Application.Common.Interfaces;

public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    IQueryable<T> Query();
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void Update(T entity);
    void Remove(T entity);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

    /// <summary>Simple materialized list for small reference/lookup tables (Skills search,
    /// Departments list) that don't need eager-loading or paging — those get a specialized
    /// repository instead (see IUserRepository's doc-comment for why Application can't
    /// otherwise call .Include()/.ToListAsync() itself).</summary>
    Task<List<T>> ListAsync(Expression<Func<T, bool>>? predicate = null, int? take = null, CancellationToken cancellationToken = default);
}
