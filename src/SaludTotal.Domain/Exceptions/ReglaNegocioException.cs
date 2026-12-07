using System;

namespace SaludTotal.Domain.Exceptions;

public class ReglaNegocioException : ExceptionManager
{
    public ReglaNegocioException(string errorCode, string message) : base(errorCode, message) {}
}
