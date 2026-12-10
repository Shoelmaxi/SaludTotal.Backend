using System;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Interfaces.Repositories;

public interface IMedicoRepository : IRepository<Medico>
{

    Task<ICollection<Medico>> GetByEspecialidadAsync(int especialidadId, CancellationToken ct = default);
    Task<Medico?> GetByIdConEspecialidadAsync(int id, CancellationToken ct = default);
    Task<(ICollection<Medico> Items, int Total)> GetPagedAsync(int? especialidadId, string? nombre, int pagina, int tamano, CancellationToken ct = default);
}
