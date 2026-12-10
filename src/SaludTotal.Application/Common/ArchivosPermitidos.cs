using System;

namespace SaludTotal.Application.Common;

public static class ArchivosPermitidos
{
    public const long TamanoMaximoFoto = 2 * 1024 * 1024;   // 2 MB

    private static readonly byte[] FirmaJpeg = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] FirmaPng = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    public static string? DetectarExtensionImagen(Stream contenido)
    {
        var cabecera = new byte[8];
        var leidos = contenido.Read(cabecera, 0, cabecera.Length);
        contenido.Position = 0;

        if (leidos >= 3 && cabecera.AsSpan(0, 3).SequenceEqual(FirmaJpeg)) return ".jpg";
        if (leidos >= 8 && cabecera.AsSpan(0, 8).SequenceEqual(FirmaPng)) return ".png";
        return null;
    }
}
