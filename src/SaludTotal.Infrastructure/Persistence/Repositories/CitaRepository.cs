using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Exceptions;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Domain.Entities;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure.Persistence.Repositories;

public class CitaRepository : Repository<Cita>, ICitaRepository
{
    public CitaRepository(ApplicationDbContext db) : base(db) {}

    public Task<CitaResponse?> GetDetalleAsync(int id, CancellationToken ct = default)
    {
        return Proyectar(_dbSet.AsNoTracking().Where(c => c.Id == id)).FirstOrDefaultAsync(ct);
    }

    public async Task<(ICollection<CitaResponse> Items, int Total)> GetPagedAsync(int? medicoId, int? pacienteId, string? estado, int pagina, int tamano, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking();

        if (medicoId.HasValue)
            query = query.Where(c => c.MedicoId == medicoId.Value);

        if (pacienteId.HasValue)
            query = query.Where(c => c.PacienteId == pacienteId.Value);

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(c => c.Estado == estado);

        return await PaginarAsync(query, pagina, tamano, ct);
    }

    public async Task<(ICollection<CitaResponse> Items, int Total)> GetByMedicoAsync(int medicoId, DateTime? fechaInicio, DateTime? fechaFin, int pagina, int tamano, CancellationToken ct = default)
    {
        var query = _dbSet.AsNoTracking().Where(c => c.MedicoId == medicoId);

        if (fechaInicio.HasValue)
            query = query.Where(c => c.FechaCita >= fechaInicio.Value);

        // fechaFin sin hora (2027-03-05) incluye el día completo.
        if (fechaFin.HasValue)
        {
            var fin = fechaFin.Value;
            query = fin.TimeOfDay == TimeSpan.Zero
                ? query.Where(c => c.FechaCita < fin.AddDays(1))
                : query.Where(c => c.FechaCita <= fin);
        }

        return await PaginarAsync(query, pagina, tamano, ct);
    }

    // Concurrencia, dos casos:
    // 1) Dos requests pasan el ExistsAsync a la vez: el índice único filtrado rechaza la segunda (2601/2627).
    // 2) Dos requests cambian la misma cita a la vez: Estado es token de concurrencia, el UPDATE lleva
    //    WHERE Estado = <valor leído>; si otro ya lo cambió afecta 0 filas y EF lanza DbUpdateConcurrencyException.
    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await base.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictoException("CITA_MODIFICADA", "La cita fue modificada por otra solicitud; vuelve a consultarla e intenta de nuevo.");
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 } sql)
        {
            if (sql.Message.Contains("IX_Cita_PacienteId_FechaCita"))
                throw new ConflictoException("CITA_PACIENTE_OCUPADO", "El paciente ya tiene una cita activa en el horario solicitado.");

            throw new ConflictoException("CITA_HORARIO_OCUPADO", "El médico ya tiene una cita activa en el horario solicitado.");
        }
    }

    private static async Task<(ICollection<CitaResponse> Items, int Total)> PaginarAsync(IQueryable<Cita> query, int pagina, int tamano, CancellationToken ct)
    {
        var total = await query.CountAsync(ct);
        var items = await Proyectar(query
            .OrderBy(c => c.FechaCita).ThenBy(c => c.Id)
            .Skip((pagina - 1) * tamano)
            .Take(tamano))
            .ToListAsync(ct);

        return (items, total);
    }

    // Proyección: SQL trae solo las columnas del DTO (con JOIN a Medico y Paciente), sin cargar entidades.
    private static IQueryable<CitaResponse> Proyectar(IQueryable<Cita> query)
    {
        return query.Select(c => new CitaResponse
        {
            Id = c.Id,
            MedicoId = c.MedicoId,
            MedicoNombre = c.Medico.NombreCompleto,
            PacienteId = c.PacienteId,
            PacienteNombre = c.Paciente.NombreCompleto,
            FechaCita = c.FechaCita,
            Motivo = c.Motivo,
            Estado = c.Estado,
            FechaRegistro = c.FechaRegistro
        });
    }
}
