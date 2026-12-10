using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Interfaces.Repositories;

public interface ICitaRepository : IRepository<Cita>
{
    Task<CitaResponse?> GetDetalleAsync(int id);
    Task<(ICollection<CitaResponse> Items, int Total)> GetPagedAsync(int? medicoId, int? pacienteId, string? estado, int pagina, int tamano);
    Task<(ICollection<CitaResponse> Items, int Total)> GetByMedicoAsync(int medicoId, DateTime? fechaInicio, DateTime? fechaFin, int pagina, int tamano);
}
