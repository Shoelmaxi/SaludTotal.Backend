using System;
using System.Buffers.Text;
using System.Security.Cryptography;
using SaludTotal.Application.Interfaces.Security;

namespace SaludTotal.Infrastructure.Security.Credentials;

public class SecretGenerator: ISecretGenerator
{
    public string GenerarClientId() => "st_" + Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLower();
    public string GenerarClientKey() => Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32));
}
