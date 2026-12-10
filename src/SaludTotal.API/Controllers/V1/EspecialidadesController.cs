using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Constants;

namespace SaludTotal.API.Controllers.V1
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [Authorize(Roles = Roles.Admin)]
    public class EspecialidadesController : ControllerBase
    {
        private readonly IEspecialidadService _especialidadService;

        public EspecialidadesController(IEspecialidadService especialidadService)
        {
            _especialidadService = especialidadService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ICollection<EspecialidadResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken ct)
        {
            var especialidades = await _especialidadService.GetAllAsync(ct);
            return Ok(especialidades);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(EspecialidadDetalleResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]

        public async Task<IActionResult> GetById(int id, CancellationToken ct)
        {
            var especialidad = await _especialidadService.GetByIdAsync(id, ct);
            return Ok(especialidad);
        }

        [HttpPost]
        [ProducesResponseType(typeof(EspecialidadResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        
        public async Task<IActionResult> CreateEspecialidad(CreateEspecialidadRequest createEspecialidadRequest, CancellationToken ct)
        {
            var createEspecialidad = await _especialidadService.CreateAsync(createEspecialidadRequest, ct);
            return CreatedAtAction(
                nameof(GetById),
                new { id = createEspecialidad.Id },
                createEspecialidad
            );
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]

        public async Task<IActionResult> UpdateEspecialidad(int id, UpdateEspecialidadRequest updateEspecialidadRequest, CancellationToken ct)
        {
            await _especialidadService.UpdateAsync(id, updateEspecialidadRequest, ct);
            return NoContent();

        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]

        public async Task<IActionResult> DeleteEspecialidad(int id, CancellationToken ct)
        {
            await _especialidadService.DeleteAsync(id, ct);
            return NoContent();

        }



    }
}
