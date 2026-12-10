using System;
using System.Data.Common;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client.Extensibility;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure.Persistence.Repositories;

public class Repository<T> : IRepository<T> where T : class
{

    protected readonly ApplicationDbContext _db;

    protected readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext db)
    {
        _db = db;

        _dbSet = db.Set<T>();

    }
    public void Add(T entidad)
    {
        _dbSet.Add(entidad);
    }

    public Task<bool> ExistsAsync(Expression<Func<T, bool>> condicion, CancellationToken ct = default)
    {
        return _dbSet.AnyAsync(condicion, ct);
    }

    public async Task<ICollection<T>> GetAllAsync(CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking().ToListAsync(ct);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _dbSet.FindAsync([id], ct);
    }

    public void Remove(T entidad)
    {
        _dbSet.Remove(entidad);
    }

    public virtual Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        return _db.SaveChangesAsync(ct);
    }

    public void Update(T entidad)
    {
        _dbSet.Update(entidad);
    }
}
