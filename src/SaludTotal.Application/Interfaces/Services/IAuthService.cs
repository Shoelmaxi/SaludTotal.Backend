using SaludTotal.Application.DTOs.Requests;
using SaludTotal.Application.DTOs.Responses;

namespace SaludTotal.Application.Interfaces.Services;

public interface IAuthService
{
    Task<TokenResponse> GenerarTokenAsync(TokenRequest request, CancellationToken ct = default);
}