using System;
using Microsoft.Extensions.Configuration;
using SaludTotal.Application.Interfaces;
using SaludTotal.Application.Interfaces.Services;

namespace SaludTotal.Infrastructure.Services.Storage;

public class LocalFileStorage : IFileStorage
{
    private readonly string _raiz;

    public LocalFileStorage(IConfiguration configuration)
    {
        _raiz = Path.GetFullPath(configuration["Storage:RootPath"] ?? "storage");
        Directory.CreateDirectory(_raiz);
    }

    public async Task<string> SaveAsync(Stream contenido, string carpeta, string extension, CancellationToken ct = default)
    {
        var referencia = Path.Combine(carpeta, $"{Guid.NewGuid():N}{extension}");
        var ruta = Path.Combine(_raiz, referencia);
        Directory.CreateDirectory(Path.GetDirectoryName(ruta)!);

        await using var archivo = File.Create(ruta);
        await contenido.CopyToAsync(archivo, ct);
        return referencia;
    }

    public Stream? OpenRead(string referencia)
    {
        var ruta = Path.Combine(_raiz, referencia);
        return File.Exists(ruta) ? File.OpenRead(ruta) : null;
    }

    public void Delete(string referencia)
    {
        var ruta = Path.Combine(_raiz, referencia);
        if (File.Exists(ruta)) File.Delete(ruta);
    }
}