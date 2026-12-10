using SaludTotal.Domain.Exceptions;

namespace SaludTotal.Application.Exceptions;

public class FormatoNoSoportadoException : ExceptionManager
{
    public FormatoNoSoportadoException(string errorCode, string message) : base(errorCode, message) {}
}
