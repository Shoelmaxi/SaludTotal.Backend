using System;

namespace SaludTotal.Domain.Exceptions;

public abstract class ExceptionManager : Exception
{
    public string ErrorCode { get; }

    protected ExceptionManager(string errorCode, string message) : base(message)
    {
        ErrorCode = errorCode;
    }
}
