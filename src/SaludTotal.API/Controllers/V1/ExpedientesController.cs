using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Constants;

namespace SaludTotal.API.Controllers.V1
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Medico}")]
    public class ExpedientesController : ControllerBase
    {
        private readonly IExpedienteService _expedienteService;

        public ExpedientesController(IExpedienteService expedienteService)
        {
            _expedienteService = expedienteService;
        }

        [HttpGet("paciente/{pacienteId:int}")]
        [ProducesResponseType(typeof(ExpedienteResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByPaciente(int pacienteId, CancellationToken ct)
        {
            var expediente = await _expedienteService.GetByPacienteIdAsync(pacienteId, ct);
            return Ok(expediente);
        }

        [HttpPut("paciente/{pacienteId:int}")]
        [ProducesResponseType(typeof(ExpedienteResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> UpsertExpediente(int pacienteId, UpsertExpedienteRequest upsertExpedienteRequest, CancellationToken ct)
        {
            var (expediente, creado) = await _expedienteService.UpsertAsync(pacienteId, upsertExpedienteRequest, ct);
            if (creado)
                return CreatedAtAction(nameof(GetByPaciente), new { pacienteId }, expediente);

            return NoContent();
        }
    }
}
