using System;
using Microsoft.EntityFrameworkCore;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Domain.Entities;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure.Persistence.Repositories;

public class PacienteRepository : Repository<Paciente>, IPacienteRepository
{
    public PacienteRepository(ApplicationDbContext db) : base(db)
    {
    }
    
    public async Task<(ICollection<Paciente> Items, int Total)> GetPagedAsync(string? busqueda, int pagina, int tamano, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            query = query.Where(p => p.NombreCompleto.Contains(busqueda) || p.Email.Contains(busqueda));
        }

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(p => p.NombreCompleto).ThenBy(p => p.Id)
            .Skip((pagina - 1) * tamano)
            .Take(tamano)
            .ToListAsync(ct);

        return (items, total);
    }
}
