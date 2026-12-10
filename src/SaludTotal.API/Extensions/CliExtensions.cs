using System;
using SaludTotal.Application.DTOs.Responses;
using SaludTotal.Application.Interfaces.Services;
using SaludTotal.Domain.Exceptions;

namespace SaludTotal.API.Extensions;

public static class CliExtensions
{
    public static async Task<bool> EjecutarCliAsync(this WebApplication app, string[] args)
    {
        string[] comandos = ["crear-cliente", "rotar-cliente", "desactivar-cliente", "activar-cliente", "crear-admin"];
        if (args.Length != 2 || !comandos.Contains(args[0])) return false;

        using var scope = app.Services.CreateScope();
        var servicio = scope.ServiceProvider.GetRequiredService<IAprovisionamientoService>();
        try
        {
            switch (args[0])
            {
                case "crear-cliente": Mostrar(await servicio.CrearClienteAsync(args[1])); break;
                case "rotar-cliente": Mostrar(await servicio.RotarClienteAsync(args[1])); break;
                case "desactivar-cliente": await servicio.CambiarEstadoClienteAsync(args[1], false); Console.WriteLine("Cliente desactivado."); break;
                case "activar-cliente": await servicio.CambiarEstadoClienteAsync(args[1], true); Console.WriteLine("Cliente activado."); break;
                case "crear-admin":
                    Console.Write("Contraseña: ");
                    await servicio.CrearAdminAsync(args[1], Console.ReadLine() ?? "");
                    Console.WriteLine("Admin creado.");
                    break;
            }
        }
        catch (ExceptionManager ex) { Console.WriteLine($"Error {ex.ErrorCode}: {ex.Message}"); }
        return true;
    }

    private static void Mostrar(ClienteApiCredencialesResponse c)
    {
        Console.WriteLine($"clientId:  {c.ClientId}");
        Console.WriteLine($"clientKey: {c.ClientKey}");
        Console.WriteLine("Guarda la clientKey ahora: no se vuelve a mostrar y en la BD solo queda su hash.");
    }
}
