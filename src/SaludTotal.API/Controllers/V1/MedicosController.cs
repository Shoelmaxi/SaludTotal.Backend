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
        public async Task<IActionResult> GetPaged([FromQuery] MedicoFiltroRequest filtro)
        {
            var medicos = await _medicoService.GetPagedAsync(filtro);
            return Ok(medicos);
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Medico}")]
        [ProducesResponseType(typeof(MedicoResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]

        public async Task<IActionResult> GetById(int id)
        {
            var medico = await _medicoService.GetByIdAsync(id);
            return Ok(medico);
        }

        [HttpGet("{id:int}/foto")]
        [Authorize(Roles = $"{Roles.Admin},{Roles.Medico}")]
        [ProducesResponseType(typeof(FileStreamResult), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFoto(int id)
        {
            var (contenido, contentType) = await _medicoService.GetFotoAsync(id);
            return File(contenido, contentType);
        }

        [HttpPut("{id:int}/foto")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(3 * 1024 * 1024)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SubirFoto(int id, IFormFile? foto)
        {
            await using var contenido = foto?.OpenReadStream() ?? Stream.Null;
            await _medicoService.SubirFotoAsync(id, contenido, foto?.Length ?? 0);
            return NoContent();
        }

        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(typeof(MedicoResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CreateMedico(CreateMedicoRequest createMedicoRequest)
        {
            var createMedico = await _medicoService.CreateAsync(createMedicoRequest);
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

        public async Task<IActionResult> UpdateMedico(int id, UpdateMedicoRequest updateMedicoRequest)
        {
            await _medicoService.UpdateAsync(id, updateMedicoRequest);
            return NoContent();

        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]

        public async Task<IActionResult> DeleteMedico(int id)
        {
            await _medicoService.DeleteAsync(id);
            return NoContent();

        }



    }
}
