using System;

namespace SaludTotal.Application.Common;

public static class CacheKeys
{
    public const string Especialidades = "especialidades:all";

    public static readonly TimeSpan Duration = TimeSpan.FromSeconds(60);

}
