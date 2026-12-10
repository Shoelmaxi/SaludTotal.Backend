using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SaludTotal.Application.DTOs.Common;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Constants;

namespace SaludTotal.API.Controllers.V1
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize]
    public class CitasController : ControllerBase
    {
        private readonly ICitaService _citaService;

        public CitasController(ICitaService citaService)
        {
            _citaService = citaService;
        }

        [HttpGet]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(typeof(PagedResult<CitaResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPaged([FromQuery] CitaFiltroRequest filtro, CancellationToken ct)
        {
            var citas = await _citaService.GetPagedAsync(filtro, ct);
            return Ok(citas);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Medico}")]
        [ProducesResponseType(typeof(CitaResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var cita = await _citaService.GetByIdAsync(id, ct);
            return Ok(cita);
        }

        [HttpGet("medico/{medicoId:int}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Medico}")]
        [ProducesResponseType(typeof(PagedResult<CitaResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByMedico(int medicoId, [FromQuery] CitaRangoRequest rango, CancellationToken ct)
        {
            var citas = await _citaService.GetByMedicoAsync(medicoId, rango, ct);
            return Ok(citas);
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(typeof(CitaResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateCita(CreateCitaRequest createCitaRequest, CancellationToken ct)
        {
            var cita = await _citaService.CreateAsync(createCitaRequest, ct);
            return CreatedAtAction(nameof(GetById), new { id = cita.Id }, cita);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> ReprogramarCita(int id, ReprogramarCitaRequest reprogramarCitaRequest, CancellationToken ct)
        {
            await _citaService.ReprogramarAsync(id, reprogramarCitaRequest, ct);
            return NoContent();
        }

        [HttpPatch("{id:int}/estado")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Medico}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> CambiarEstado(int id, CambiarEstadoCitaRequest cambiarEstadoCitaRequest, CancellationToken ct)
        {
            await _citaService.CambiarEstadoAsync(id, cambiarEstadoCitaRequest, ct);
            return NoContent();
        }
    }
}
