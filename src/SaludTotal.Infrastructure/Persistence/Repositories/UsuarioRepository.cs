using System;
using Microsoft.EntityFrameworkCore;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Domain.Entities;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure.Persistence.Repositories;

public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(ApplicationDbContext db) : base(db) {}

    public async Task<Usuario?> GetByMedicoIdAsync(int medicoId, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(u => u.MedicoId == medicoId, ct);

    public async Task<Usuario?> GetByNombreUsuarioAsync(string nombreUsuario, CancellationToken ct = default)
        => await _dbSet.FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario, ct);
}

