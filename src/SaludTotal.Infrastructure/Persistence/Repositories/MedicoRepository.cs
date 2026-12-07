using System;
using System.Net.Quic;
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

    public async Task<(ICollection<Medico> Items, int Total)> GetPagedAsync(int? especialidadId, string? nombre, int pagina, int tamano)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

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
        .OrderBy(m => m.NombreCompleto)
        .Skip((pagina - 1) * tamano)
        .Take(tamano)
        .ToListAsync();

        return (items, total);
    }
}
