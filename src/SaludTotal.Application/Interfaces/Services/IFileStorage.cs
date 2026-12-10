using System;

namespace SaludTotal.Application.Interfaces.Services;

public interface IFileStorage
{
    Task<string> SaveAsync(Stream contenido, string carpeta, string extension);
    Stream? OpenRead(string referencia);
    void Delete(string referencia);
}
