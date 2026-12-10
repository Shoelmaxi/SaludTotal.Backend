using System;
using System.Linq.Expressions;

namespace SaludTotal.Application.Interfaces.Repositories;

public interface IRepository<T> where T : class
{
    Task<ICollection<T>> GetAllAsync(CancellationToken ct = default);

    Task<T?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<bool> ExistsAsync(Expression<Func<T, bool>> condicion, CancellationToken ct = default);

    void Add(T entidad);
    void Update(T entidad);
    void Remove(T entidad);

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
