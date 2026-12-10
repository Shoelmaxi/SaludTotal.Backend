using System;
using Microsoft.EntityFrameworkCore;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Domain.Entities;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure.Persistence.Repositories;

public class ClienteApiRepository : Repository<ClienteApi>, IClienteApiRepository
{
    public ClienteApiRepository(ApplicationDbContext db) : base(db){}

    public Task<ClienteApi?> GetByClienteIdAsync(string clienteId, CancellationToken ct = default) =>
    _dbSet.FirstOrDefaultAsync(c => c.ClienteId == clienteId, ct);
}
