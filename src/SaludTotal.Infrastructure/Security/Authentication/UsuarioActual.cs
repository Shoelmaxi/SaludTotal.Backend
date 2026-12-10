using Microsoft.AspNetCore.Http;
using SaludTotal.Application.Interfaces.Security;
using SaludTotal.Domain.Constants;

namespace SaludTotal.Infrastructure.Security.Authentication;

public class UsuarioActual : IUsuarioActual
{
    private readonly IHttpContextAccessor _accessor;

    public UsuarioActual(IHttpContextAccessor accessor)
    {
        _accessor = accessor;
    }

    public bool EsAdmin => _accessor.HttpContext?.User.IsInRole(Roles.Admin) ?? false;

    public int? MedicoId =>
        int.TryParse(_accessor.HttpContext?.User.FindFirst("medico_id")?.Value, out var id) ? id : null;
}