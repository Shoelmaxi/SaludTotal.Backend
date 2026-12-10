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
    public class MedicosController : ControllerBase
    {
        private readonly IMedicoService _medicoService;

        public MedicosController(IMedicoService medicoService)
        {
            _medicoService = medicoService;
        }

        [HttpGet]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(typeof(PagedResult<MedicoResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPaged([FromQuery] MedicoFiltroRequest filtro, CancellationToken ct)
        {
            var medicos = await _medicoService.GetPagedAsync(filtro, ct);
            return Ok(medicos);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Medico}")]
        [ProducesResponseType(typeof(MedicoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]

        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var medico = await _medicoService.GetByIdAsync(id, ct);
            return Ok(medico);
        }

        [HttpGet("{id:int}/foto")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Medico}")]
        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFoto(int id, CancellationToken ct)
        {
            var (contenido, contentType) = await _medicoService.GetFotoAsync(id, ct);
            return File(contenido, contentType);
        }

        [HttpPut("{id:int}/foto")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(3 * 1024 * 1024)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status415UnsupportedMediaType)]
        public async Task<IActionResult> SubirFoto(int id, IFormFile? foto, CancellationToken ct)
        {
            await using var contenido = foto?.OpenReadStream() ?? Stream.Null;
            await _medicoService.SubirFotoAsync(id, contenido, foto?.Length ?? 0, ct);
            return NoContent();
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(typeof(MedicoResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateMedico(CreateMedicoRequest createMedicoRequest, CancellationToken ct)
        {
            var createMedico = await _medicoService.CreateAsync(createMedicoRequest, ct);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createMedico.Id },
                createMedico
            );
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]

        public async Task<IActionResult> UpdateMedico(int id, UpdateMedicoRequest updateMedicoRequest, CancellationToken ct)
        {
            await _medicoService.UpdateAsync(id, updateMedicoRequest, ct);
            return NoContent();

        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]

        public async Task<IActionResult> DeleteMedico(int id, CancellationToken ct)
        {
            await _medicoService.DeleteAsync(id, ct);
            return NoContent();

        }



    }
}
