using System;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Interfaces.Repositories;

public interface IUsuarioRepository : IRepository<Usuario>
{
    Task<Usuario?> GetByMedicoIdAsync(int medicoId);
    Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario); 
}