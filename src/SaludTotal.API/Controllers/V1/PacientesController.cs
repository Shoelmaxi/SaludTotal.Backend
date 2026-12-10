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
    [Authorize(Roles = Roles.Admin)]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteService _pacienteService;

        public PacientesController(IPacienteService pacienteService)
        {
            _pacienteService = pacienteService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(PagedResult<PacienteResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPaged([FromQuery] PacienteFiltroRequest filtro, CancellationToken ct)
        {
            var pacientes = await _pacienteService.GetPagedAsync(filtro, ct);
            return Ok(pacientes);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(PacienteResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]

        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var paciente = await _pacienteService.GetByIdAsync(id, ct);
            return Ok(paciente);
        }

        [HttpPost]
        [ProducesResponseType(typeof(PacienteResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreatePaciente(CreatePacienteRequest createPacienteRequest, CancellationToken ct)
        {
            var createPaciente = await _pacienteService.CreateAsync(createPacienteRequest, ct);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createPaciente.Id },
                createPaciente
            );
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]

        public async Task<IActionResult> UpdatePaciente(int id, UpdatePacienteRequest updatePacienteRequest, CancellationToken ct)
        {
            await _pacienteService.UpdateAsync(id, updatePacienteRequest, ct);
            return NoContent();

        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]

        public async Task<IActionResult> DeletePaciente(int id, CancellationToken ct)
        {
            await _pacienteService.DeleteAsync(id, ct);
            return NoContent();

        }
    }
}
