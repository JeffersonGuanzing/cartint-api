using cartint_api.Models.Interfaces.Core.Repositories;
using NPOI.SS.Formula.Functions;

namespace cartint_api.Models.Interfaces.Core.Services;

public interface IUnitOfWork : IDisposable
{
    IRepository<T> Repository<T>() where T : class;
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
    T GetService<T>() where T : class;
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
    bool IsTransactionActive();
}