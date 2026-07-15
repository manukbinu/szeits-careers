using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class Repository<T>(SzeitsDbContext context) : IRepository<T> where T : class
{
    /// <summary>Exposed protected (not private) so derived repositories — UserRepository,
    /// RefreshTokenRepository — can build .Include() query shapes without re-capturing the
    /// DbContext themselves (which would trigger CS9107, double-capture of the same instance).</summary>
    protected readonly DbSet<T> Set = context.Set<T>();

    public Task<T?> GetByIdAsync(long id, CancellationToken cancellationToken = default) =>
        Set.FindAsync([id], cancellationToken).AsTask();

    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default) =>
        Set.FirstOrDefaultAsync(predicate, cancellationToken);

    public IQueryable<T> Query() => Set.AsQueryable();

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default) =>
        await Set.AddAsync(entity, cancellationToken);

    public void Update(T entity) => Set.Update(entity);

    public void Remove(T entity) => Set.Remove(entity);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default) =>
        Set.AnyAsync(predicate, cancellationToken);
}
