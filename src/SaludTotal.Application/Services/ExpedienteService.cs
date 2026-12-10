using FluentValidation;
using Mapster;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Exceptions;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Application.Interfaces.Security;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Constants;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Services;

public class ExpedienteService : IExpedienteService
{
    private readonly IExpedienteRepository _repo;
    private readonly IRepository<Paciente> _repoPaciente;
    private readonly IRepository<Cita> _repoCita;
    private readonly IUsuarioActual _usuarioActual;
    private readonly IValidator<UpsertExpedienteRequest> _upsertValidator;

    public ExpedienteService(
        IExpedienteRepository repo,
        IRepository<Paciente> repoPaciente,
        IRepository<Cita> repoCita,
        IUsuarioActual usuarioActual,
        IValidator<UpsertExpedienteRequest> upsertValidator)
    {
        _repo = repo;
        _repoPaciente = repoPaciente;
        _repoCita = repoCita;
        _usuarioActual = usuarioActual;
        _upsertValidator = upsertValidator;
    }

    public async Task<ExpedienteResponse> GetByPacienteIdAsync(int pacienteId, CancellationToken ct = default)
    {
        await ValidarAccesoAlPacienteAsync(pacienteId, ct);
        await ValidarPacienteExisteAsync(pacienteId, ct);

        var expediente = await _repo.GetByPacienteIdAsync(pacienteId, ct)
            ?? throw new RecursoNoEncontradoException("EXPEDIENTE_NO_ENCONTRADO", $"El paciente con id {pacienteId} no tiene expediente");
        return expediente.Adapt<ExpedienteResponse>();
    }

    public async Task<(ExpedienteResponse Expediente, bool Creado)> UpsertAsync(int pacienteId, UpsertExpedienteRequest request, CancellationToken ct = default)
    {
        await ValidarAccesoAlPacienteAsync(pacienteId, ct);
        await _upsertValidator.ValidateAndThrowAsync(request, ct);
        await ValidarPacienteExisteAsync(pacienteId, ct);

        var expediente = await _repo.GetByPacienteIdAsync(pacienteId, ct);
        var creado = expediente == null;
        if (expediente == null)
        {
            expediente = new Expediente { PacienteId = pacienteId };
            _repo.Add(expediente);
        }

        expediente.Alergias = Limpiar(request.Alergias);
        expediente.MedicamentosActuales = Limpiar(request.MedicamentosActuales);
        expediente.Notas = Limpiar(request.Notas);

        await _repo.SaveChangesAsync(ct);
        return (expediente.Adapt<ExpedienteResponse>(), creado);
    }

    // Médico: solo pacientes con al menos una cita asignada a él (Programada, Confirmada o Completada;
    // una cita Cancelada no cuenta como asignada). Si el paciente no existe
    // tampoco tiene citas con él, así que recibe 403 igual y no se revela qué ids existen.
    private async Task ValidarAccesoAlPacienteAsync(int pacienteId, CancellationToken ct)
    {
        if (_usuarioActual.EsAdmin) return;

        var medicoId = _usuarioActual.MedicoId;
        if (medicoId == null || !await _repoCita.ExistsAsync(c => c.PacienteId == pacienteId && c.MedicoId == medicoId
                && c.Estado != EstadosCita.Cancelada, ct))
            throw new AccesoDenegadoException("ACCESO_DENEGADO", "Solo puedes acceder a expedientes de pacientes con citas asignadas a ti");
    }

    private async Task ValidarPacienteExisteAsync(int pacienteId, CancellationToken ct)
    {
        if (!await _repoPaciente.ExistsAsync(p => p.Id == pacienteId, ct))
            throw new RecursoNoEncontradoException("PACIENTE_NO_ENCONTRADO", $"El paciente con id {pacienteId} no existe");
    }

    private static string? Limpiar(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}
