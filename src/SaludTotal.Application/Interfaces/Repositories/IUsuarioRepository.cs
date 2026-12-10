using System;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Interfaces.Repositories;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> GetByMedicoIdAsync(int medicoId, CancellationToken ct = default);
    Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default); 
}