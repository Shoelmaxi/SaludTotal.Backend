using System;

namespace SaludTotal.Application.Interfaces.Security;

public interface ISecretGenerator
{
    string GenerarClientId();
    string GenerarClientKey();
}
