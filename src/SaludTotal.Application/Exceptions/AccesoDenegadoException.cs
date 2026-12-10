using SaludTotal.Domain.Exceptions;

namespace SaludTotal.Application.Exceptions;

public class AccesoDenegadoException : ExceptionManager
{
    public AccesoDenegadoException(string errorCode, string message) : base(errorCode, message) {}
}