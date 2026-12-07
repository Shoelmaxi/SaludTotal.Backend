using System;
using System.Linq.Expressions;

namespace SaludTotal.Application.Interfaces.Repositories;

public interface IRepository<T> where T : class
{
    Task<ICollection<T>> GetAllAsync();

    Task<T?> GetByIdAsync(int id);

    Task<bool> ExistsAsync(Expression<Func<T, bool>> condicion);

    void Add(T entidad);
    void Update(T entidad);
    void Remove(T entidad);

    Task<int> SaveChangesAsync();
}
