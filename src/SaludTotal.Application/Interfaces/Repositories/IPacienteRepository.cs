using System;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Interfaces.Repositories;

public interface IPacienteRepository : IRepository<Paciente>
{
    Task<(ICollection<Paciente> Items, int Total)> GetPagedAsync(string? busqueda, int pagina, int tamano, CancellationToken ct = default);
}
