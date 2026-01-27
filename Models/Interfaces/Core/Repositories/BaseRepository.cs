using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace cartint_api.Models.Interfaces.Core.Repositories;

public abstract class BaseRepository<T> : IRepository<T> where T : class
{
    private readonly DbContext _context;
    private readonly DbSet<T> _dbSet;

    protected BaseRepository(DbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<IQueryable<T>> GetByIdAsync(Guid entityId, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(e => EF.Property<Guid>(e, "guid") == entityId);
        return await Task.FromResult(query);
    }

    public async Task<IQueryable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await Task.FromResult(_dbSet.AsQueryable());
    }

    public async Task<T> AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
        return entity;
    }

    public async Task<IEnumerable<T>> AddMultipleAsync(IEnumerable<T> entities,
        CancellationToken cancellationToken = default)
    {
        var entityList = entities.ToList();

        foreach (var entity in entityList)
        {
            var entry = _context.Entry(entity);
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified ||
                entry.State == EntityState.Unchanged) entry.State = EntityState.Detached;
        }

        var trackedEntities = _context.ChangeTracker.Entries<T>().ToList();
        foreach (var entry in trackedEntities) entry.State = EntityState.Detached;

        await _dbSet.AddRangeAsync(entityList, cancellationToken);

        return entityList;
    }

    public async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken = default)
    {
        var key = _context.Model.FindEntityType(typeof(T)).FindPrimaryKey().Properties
            .Select(p => p.Name).Single();

        var keyValue = entity.GetType().GetProperty(key).GetValue(entity, null);
        var existingEntity = _context.ChangeTracker.Entries<T>()
            .FirstOrDefault(e => e.Property(key).CurrentValue.Equals(keyValue));

        if (existingEntity != null) _context.Entry(existingEntity.Entity).State = EntityState.Detached;

        var dbEntity = await _dbSet.FindAsync(new[] { keyValue }, cancellationToken);
        if (dbEntity != null)
        {
            _context.Entry(dbEntity).CurrentValues.SetValues(entity);
            _context.Entry(dbEntity).State = EntityState.Modified;
        }
        else
        {
            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
        }

        return entity;
    }

    public async Task<IEnumerable<T>> UpdateMultipleAsync(IEnumerable<T> entities,
        CancellationToken cancellationToken = default)
    {
        var entityList = entities.ToList();

        foreach (var entity in entityList)
        {
            var entry = _context.Entry(entity);
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified ||
                entry.State == EntityState.Unchanged) entry.State = EntityState.Detached;
        }

        var trackedEntities = _context.ChangeTracker.Entries<T>().ToList();
        foreach (var entry in trackedEntities) entry.State = EntityState.Detached;

        _dbSet.UpdateRange(entityList);

        return entityList;
    }

    public async Task<T> DeleteAsync(Guid entityId, CancellationToken cancellationToken = default)
    {
        var query = await GetByIdAsync(entityId, cancellationToken);
        var entity = await query.FirstOrDefaultAsync(cancellationToken);
        if (entity == null)
            throw new Exception($"Entity of type {typeof(T).Name} with ID {entityId} not found.");

        var propertyDeleted = entity.GetType().GetProperty("_deleted");
        var propertyActive = entity.GetType().GetProperty("_active");
        if (propertyDeleted == null || propertyDeleted.PropertyType != typeof(bool) ||
            propertyActive == null || propertyActive.PropertyType != typeof(bool)) return entity;

        propertyDeleted.SetValue(entity, true);
        propertyActive.SetValue(entity, false);
        _dbSet.Update(entity);

        return entity;
    }

    public async Task<IQueryable<T>> QueryAsync(IEnumerable<Expression<Func<T, object>>>? includes = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet.AsQueryable();
        if (includes != null) query = includes.Aggregate(query, (current, include) => current.Include(include));
        return await Task.FromResult(query);
    }
}