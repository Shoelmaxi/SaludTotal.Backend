using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Interfaces.Repositories;

public interface IExpedienteRepository : IRepository<Expediente>
{
    Task<Expediente?> GetByPacienteIdAsync(int pacienteId, CancellationToken ct = default);
}
