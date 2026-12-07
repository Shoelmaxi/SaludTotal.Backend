using System;
using SaludTotal.Domain.Exceptions;    

namespace SaludTotal.Application.Exceptions;

public class ConflictoException : ExceptionManager
{
    public ConflictoException(string errorCode, string message) : base(errorCode, message) {}
}
