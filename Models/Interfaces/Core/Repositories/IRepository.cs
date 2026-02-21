using System.Linq.Expressions;

namespace cartint_api.Models.Interfaces.Core.Repositories;

public interface IRepository<T>
{
    Task<IQueryable<T>> GetByIdAsync(Guid entityId, CancellationToken cancellationToken = default);
    Task<IQueryable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<T> AddAsync(T entity, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> AddMultipleAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default);
    Task<IEnumerable<T>> UpdateMultipleAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);
    void Delete(T entity);
    Task<IQueryable<T>> QueryAsync(IEnumerable<Expression<Func<T, object>>>? includes = null,
        CancellationToken cancellationToken = default);
    IQueryable<T> GetQueryable(CancellationToken cancellationToken = default);
}