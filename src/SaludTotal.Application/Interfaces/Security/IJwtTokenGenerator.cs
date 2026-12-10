using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Application.Interfaces.Security;

public interface IJwtTokenGenerator
{
    TokenResponse Generar(Usuario usuario, string clienteId);
}
