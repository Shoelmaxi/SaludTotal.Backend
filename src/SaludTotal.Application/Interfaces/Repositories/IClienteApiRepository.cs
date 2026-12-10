using System;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Interfaces.Repositories;

public interface IClienteApiRepository : IRepository<ClienteApi>
{
    Task<ClienteApi?> GetByClienteIdAsync(string clienteId, CancellationToken ct = default);
}
