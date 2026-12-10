using FluentValidation;
using SaludTotal.Application.DTOs.Common;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Exceptions;
using SaludTotal.Application.Interfaces.Repositories;
using SaludTotal.Application.Interfaces.Security;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Constants;
using SaludTotal.Domain.Entities;
using SaludTotal.Domain.Exceptions;

namespace SaludTotal.Application.Services;

public class CitaService : ICitaService
{
    private readonly ICitaRepository _repo;
    private readonly IRepository<Medico> _repoMedico;
    private readonly IRepository<Paciente> _repoPaciente;
    private readonly IUsuarioActual _usuarioActual;
    private readonly IValidator<CreateCitaRequest> _createValidator;
    private readonly IValidator<ReprogramarCitaRequest> _reprogramarValidator;
    private readonly IValidator<CambiarEstadoCitaRequest> _estadoValidator;
    private readonly IValidator<CitaFiltroRequest> _filtroValidator;
    private readonly IValidator<CitaRangoRequest> _rangoValidator;

    public CitaService(
        ICitaRepository repo,
        IRepository<Medico> repoMedico,
        IRepository<Paciente> repoPaciente,
        IUsuarioActual usuarioActual,
        IValidator<CreateCitaRequest> createValidator,
        IValidator<ReprogramarCitaRequest> reprogramarValidator,
        IValidator<CambiarEstadoCitaRequest> estadoValidator,
        IValidator<CitaFiltroRequest> filtroValidator,
        IValidator<CitaRangoRequest> rangoValidator)
    {
        _repo = repo;
        _repoMedico = repoMedico;
        _repoPaciente = repoPaciente;
        _usuarioActual = usuarioActual;
        _createValidator = createValidator;
        _reprogramarValidator = reprogramarValidator;
        _estadoValidator = estadoValidator;
        _filtroValidator = filtroValidator;
        _rangoValidator = rangoValidator;
    }

    public async Task<PagedResult<CitaResponse>> GetPagedAsync(CitaFiltroRequest filtro, CancellationToken ct = default)
    {
        await _filtroValidator.ValidateAndThrowAsync(filtro, ct);
        var (items, total) = await _repo.GetPagedAsync(filtro.MedicoId, filtro.PacienteId, filtro.Estado, filtro.Pagina, filtro.TamanoPagina, ct);
        return new PagedResult<CitaResponse>
        {
            Items = items.ToList(),
            Pagina = filtro.Pagina,
            Tamano = filtro.TamanoPagina,
            Total = total
        };
    }

    public async Task<CitaResponse> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var cita = await _repo.GetDetalleAsync(id, ct);
        ValidarAccesoALaCita(cita?.MedicoId);
        return cita ?? throw new RecursoNoEncontradoException("CITA_NO_ENCONTRADA", $"La cita con id {id} no existe");
    }

    public async Task<PagedResult<CitaResponse>> GetByMedicoAsync(int medicoId, CitaRangoRequest rango, CancellationToken ct = default)
    {
        if (!_usuarioActual.EsAdmin && _usuarioActual.MedicoId != medicoId)
            throw new AccesoDenegadoException("ACCESO_DENEGADO", "Solo puedes ver tus propias citas");

        await _rangoValidator.ValidateAndThrowAsync(rango, ct);

        if (!await _repoMedico.ExistsAsync(m => m.Id == medicoId, ct))
            throw new RecursoNoEncontradoException("MEDICO_NO_ENCONTRADO", $"El médico con id {medicoId} no existe");

        var (items, total) = await _repo.GetByMedicoAsync(medicoId, rango.FechaInicio, rango.FechaFin, rango.Pagina, rango.TamanoPagina, ct);
        return new PagedResult<CitaResponse>
        {
            Items = items.ToList(),
            Pagina = rango.Pagina,
            Tamano = rango.TamanoPagina,
            Total = total
        };
    }

    public async Task<CitaResponse> CreateAsync(CreateCitaRequest request, CancellationToken ct = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, ct);

        if (!await _repoMedico.ExistsAsync(m => m.Id == request.MedicoId, ct))
            throw new RecursoNoEncontradoException("MEDICO_NO_ENCONTRADO", $"El médico con id {request.MedicoId} no existe");

        if (!await _repoPaciente.ExistsAsync(p => p.Id == request.PacienteId, ct))
            throw new RecursoNoEncontradoException("PACIENTE_NO_ENCONTRADO", $"El paciente con id {request.PacienteId} no existe");

        await ValidarHorarioLibreAsync(request.MedicoId, request.PacienteId, request.FechaCita, idExcluido: 0, ct);

        var cita = new Cita
        {
            MedicoId = request.MedicoId,
            PacienteId = request.PacienteId,
            FechaCita = request.FechaCita,
            Motivo = request.Motivo.Trim(),
            Estado = EstadosCita.Programada,
            FechaRegistro = DateTime.UtcNow
        };

        _repo.Add(cita);
        await _repo.SaveChangesAsync(ct);
        return (await _repo.GetDetalleAsync(cita.Id, ct))!;
    }

    public async Task ReprogramarAsync(int id, ReprogramarCitaRequest request, CancellationToken ct = default)
    {
        await _reprogramarValidator.ValidateAndThrowAsync(request, ct);

        var cita = await _repo.GetByIdAsync(id, ct)
            ?? throw new RecursoNoEncontradoException("CITA_NO_ENCONTRADA", $"La cita con id {id} no existe");

        if (cita.Estado != EstadosCita.Programada)
            throw new ReglaNegocioException("CITA_NO_REPROGRAMABLE", $"Solo se pueden reprogramar citas en estado {EstadosCita.Programada}; esta está {cita.Estado}");

        await ValidarHorarioLibreAsync(cita.MedicoId, cita.PacienteId, request.FechaCita, idExcluido: id, ct);

        cita.FechaCita = request.FechaCita;
        cita.Motivo = request.Motivo.Trim();
        await _repo.SaveChangesAsync(ct);
    }

    public async Task CambiarEstadoAsync(int id, CambiarEstadoCitaRequest request, CancellationToken ct = default)
    {
        var cita = await _repo.GetByIdAsync(id, ct);
        ValidarAccesoALaCita(cita?.MedicoId);

        await _estadoValidator.ValidateAndThrowAsync(request, ct);

        if (cita == null)
            throw new RecursoNoEncontradoException("CITA_NO_ENCONTRADA", $"La cita con id {id} no existe");

        if (!EstadosCita.PuedeCambiar(cita.Estado, request.Estado))
            throw new ReglaNegocioException("TRANSICION_INVALIDA", $"No se puede pasar de {cita.Estado} a {request.Estado}");

        cita.Estado = request.Estado;
        await _repo.SaveChangesAsync(ct);
    }

    private async Task ValidarHorarioLibreAsync(int medicoId, int pacienteId, DateTime fecha, int idExcluido, CancellationToken ct)
    {
        if (await _repo.ExistsAsync(c => c.MedicoId == medicoId && c.FechaCita == fecha && c.Id != idExcluido
                && (c.Estado == EstadosCita.Programada || c.Estado == EstadosCita.Confirmada), ct))
            throw new ConflictoException("CITA_HORARIO_OCUPADO", "El médico ya tiene una cita activa en el horario solicitado.");

        if (await _repo.ExistsAsync(c => c.PacienteId == pacienteId && c.FechaCita == fecha && c.Id != idExcluido
                && (c.Estado == EstadosCita.Programada || c.Estado == EstadosCita.Confirmada), ct))
            throw new ConflictoException("CITA_PACIENTE_OCUPADO", "El paciente ya tiene una cita activa en el horario solicitado.");
    }

    // Médico: si la cita no existe o es de otro médico responde 403 igual, así no revela qué ids existen.
    private void ValidarAccesoALaCita(int? medicoIdDeLaCita)
    {
        if (!_usuarioActual.EsAdmin && (medicoIdDeLaCita == null || medicoIdDeLaCita != _usuarioActual.MedicoId))
            throw new AccesoDenegadoException("ACCESO_DENEGADO", "Solo puedes acceder a tus propias citas");
    }
}
