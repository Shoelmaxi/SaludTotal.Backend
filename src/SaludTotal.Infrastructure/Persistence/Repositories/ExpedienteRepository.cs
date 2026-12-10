using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SaludTotal.Application.Exceptions;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Domain.Entities;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure.Persistence.Repositories;

public class ExpedienteRepository : Repository<Expediente>, IExpedienteRepository
{
    public ExpedienteRepository(ApplicationDbContext db) : base(db) {}

    public Task<Expediente?> GetByPacienteIdAsync(int pacienteId, CancellationToken ct = default)
    {
        return _dbSet.FirstOrDefaultAsync(e => e.PacienteId == pacienteId, ct);
    }

    // Dos PUT simultáneos que crean el expediente: el índice único de PacienteId rechaza el segundo.
    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await base.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            throw new ConflictoException("EXPEDIENTE_MODIFICADO", "Otra solicitud acaba de crear el expediente de este paciente; vuelve a enviar el PUT para actualizarlo.");
        }
    }
}
