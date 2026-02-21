using cartint_api.Models.Entities;
using cartint_api.Models.Interfaces.Core.Repositories;
using cartint_api.Models.Interfaces.Core.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;

namespace cartint_api.Models.Classes.Helpers.Transaction;

public class UnitOfWork<TContext> : IUnitOfWork where TContext : DbContext
{
    private readonly CarTintContext _context;
    private IDbContextTransaction _transaction;
    private readonly IServiceProvider _serviceProvider;
    private bool _disposed;

    public UnitOfWork(CarTintContext dbContext, IServiceProvider serviceProvider)
    {
        _context = dbContext;
        _serviceProvider = serviceProvider;
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(UnitOfWork<TContext>));

        if (_transaction == null) _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task BeginReadOnlyTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction == null)
            _transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Snapshot, cancellationToken);
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        if (_disposed) throw new ObjectDisposedException(nameof(UnitOfWork<CarTintContext>));

        try
        {
            await _context.SaveChangesAsync(cancellationToken);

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
        if (_disposed) throw new ObjectDisposedException(nameof(UnitOfWork<CarTintContext>));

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
        if (_disposed) throw new ObjectDisposedException(nameof(UnitOfWork<CarTintContext>));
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

        if (_context != null) await _context.DisposeAsync();

        _disposed = true;
    }

    public void Dispose()
    {
        if (_disposed) return;

        _transaction?.Dispose();
        _context?.Dispose();
        _disposed = true;

        GC.SuppressFinalize(this);
    }

    public IRepository<T> Repository<T>() where T : class =>
        _serviceProvider.GetRequiredService<IRepository<T>>();

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}