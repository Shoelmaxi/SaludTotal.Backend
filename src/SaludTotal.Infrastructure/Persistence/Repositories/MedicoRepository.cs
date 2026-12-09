using System;
using Microsoft.EntityFrameworkCore;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Domain.Entities;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure.Persistence.Repositories;

public class MedicoRepository : Repository<Medico>, IMedicoRepository
{
    public MedicoRepository(ApplicationDbContext db) : base(db) {}

    public async Task<ICollection<Medico>> GetByEspecialidadAsync(int especialidadId)
    {
        return await _dbSet.AsNoTracking().Where(m => m.EspecialidadId == especialidadId).OrderBy(m => m.NombreCompleto).ToListAsync();
    
    }

    public async Task<Medico?> GetByIdConEspecialidadAsync(int id)
{
    return await _dbSet.AsNoTracking()
        .Include(m => m.Especialidad)
        .FirstOrDefaultAsync(m => m.Id == id);
}

    public async Task<(ICollection<Medico> Items, int Total)> GetPagedAsync(int? especialidadId, string? nombre, int pagina, int tamano)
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

        var total = await query.CountAsync();

        var items = await query
        .OrderBy(m => m.NombreCompleto).ThenBy(m => m.Id)
        .Skip((pagina - 1) * tamano)
        .Take(tamano)
        .ToListAsync();

        return (items, total);
    }
}
