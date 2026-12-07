using System;

using SaludTotal.Domain.Exceptions;    

namespace SaludTotal.Application.Exceptions;

public class RecursoNoEncontradoException : ExceptionManager
{
    public RecursoNoEncontradoException(string errorCode, string message) : base(errorCode, message) {}

}
