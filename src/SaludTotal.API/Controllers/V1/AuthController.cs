using Microsoft.AspNetCore.Mvc;
using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Interfaces.Services;

namespace SaludTotal.API.Controllers.V1;

[Route("api/v1/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("token")]
    [ProducesResponseType(typeof(TokenResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Token(TokenRequest request)
    {
        var token = await _authService.GenerarTokenAsync(request);
        return Ok(token);
    }
}