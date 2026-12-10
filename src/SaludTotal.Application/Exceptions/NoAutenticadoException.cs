using SaludTotal.Domain.Exceptions;

namespace SaludTotal.Application.Exceptions;

public class NoAutenticadoException : ExceptionManager
{
    public NoAutenticadoException(string errorCode, string message) : base(errorCode, message) {}
}