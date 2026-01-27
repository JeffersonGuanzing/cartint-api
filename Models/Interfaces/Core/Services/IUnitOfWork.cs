namespace cartint_api.Models.Interfaces.Core.Services;

public interface IUnitOfWork : IDisposable
{
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
    T GetService<T>() where T : class;
    bool IsTransactionActive();
}