namespace SaludTotal.Application.Interfaces.Security;

public interface IUsuarioActual
{
    bool EsAdmin { get; }
    int? MedicoId { get; }
}