using System;
using Microsoft.EntityFrameworkCore;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Domain.Entities;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure.Persistence.Repositories;

public class MedicoRepository : Repository<Medico>, IMedicoRepository
{
    public MedicoRepository(ApplicationDbContext db) : base(db) {}

    public async Task<ICollection<Medico>> GetByEspecialidadAsync(int especialidadId, CancellationToken ct = default)
    {
        return await _dbSet.AsNoTracking().Where(m => m.EspecialidadId == especialidadId).OrderBy(m => m.NombreCompleto).ToListAsync(ct);
    
    }

    public async Task<Medico?> GetByIdConEspecialidadAsync(int id, CancellationToken ct = default)
{
    return await _dbSet.AsNoTracking()
        .Include(m => m.Especialidad)
        .FirstOrDefaultAsync(m => m.Id == id, ct);
}

    public async Task<(ICollection<Medico> Items, int Total)> GetPagedAsync(int? especialidadId, string? nombre, int pagina, int tamano, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking().Include(m => m.Especialidad).AsQueryable();

        if (especialidadId.HasValue)
        {
        query = query.Where(m  => m.EspecialidadId == especialidadId.Value);
        }

        if(!string.IsNullOrWhiteSpace(nombre))
        {
        query = query.Where(m => m.NombreCompleto.Contains(nombre));
        }

        var total = await query.CountAsync(ct);

        var items = await query
        .OrderBy(m => m.NombreCompleto).ThenBy(m => m.Id)
        .Skip((pagina - 1) * tamano)
        .Take(tamano)
        .ToListAsync(ct);

        return (items, total);
    }
}
