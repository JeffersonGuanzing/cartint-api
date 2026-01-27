using cartint_api.Models.Interfaces.Core.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace cartint_api.Models.Classes.Helpers.Transaction;

public class UnitOfWork<TContext> : IUnitOfWork where TContext : DbContext
{
    private readonly TContext _dbContext;
    private IDbContextTransaction _transaction;
    private readonly IServiceProvider _serviceProvider;
    private bool _disposed;

    public UnitOfWork(TContext dbContext, IServiceProvider serviceProvider)
    {
        _dbContext = dbContext;
        _serviceProvider = serviceProvider;
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(UnitOfWork<TContext>));

        if (_transaction == null) _transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task BeginReadOnlyTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            _transaction = await _dbContext.Database.BeginTransactionAsync(IsolationLevel.Snapshot, cancellationToken);
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(UnitOfWork<TContext>));

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);

            if (_transaction != null) await _transaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await _transaction.RollbackAsync(cancellationToken);
            throw new DbUpdateConcurrencyException("A concurrency error occurred while saving changes.", ex);
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(UnitOfWork<TContext>));

        try
        {
            if (_transaction != null) await _transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public bool IsTransactionActive()
    {
        return _transaction != null;
    }

    public T GetService<T>() where T : class
    {
        if (_disposed) throw new ObjectDisposedException(nameof(UnitOfWork<TContext>));
        return _serviceProvider.GetRequiredService<T>();
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;

        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }

        if (_dbContext != null) await _dbContext.DisposeAsync();

        _disposed = true;
    }

    public void Dispose()
    {
        if (_disposed) return;

        _transaction?.Dispose();
        _dbContext?.Dispose();
        _disposed = true;

        GC.SuppressFinalize(this);
    }
}