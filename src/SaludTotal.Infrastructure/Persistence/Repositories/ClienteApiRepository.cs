using System;
using Microsoft.EntityFrameworkCore;
using SaludTotal.Domain.Entities;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure.Persistence.Repositories;

public class ClienteApiRepository : Repository<ClienteApi>
{
    public ClienteApiRepository(ApplicationDbContext db) : base(db)
    {
    }

    public Task<ClienteApi?> GetByClienteIdAsync(string clienteId) =>
    _dbSet.FirstOrDefaultAsync(c => c.ClienteId == clienteId);
}
