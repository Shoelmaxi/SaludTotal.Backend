using SaludTotal.Domain.Exceptions;

namespace SaludTotal.Application.Exceptions;

public class ArchivoDemasiadoGrandeException : ExceptionManager
{
    public ArchivoDemasiadoGrandeException(string errorCode, string message) : base(errorCode, message) {}
}
