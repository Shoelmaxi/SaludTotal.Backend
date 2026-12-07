using Microsoft.EntityFrameworkCore;
using SaludTotal.Domain.Entities;
using SaludTotal.Infrastructure.Persistence.Context;

namespace SaludTotal.Infrastructure.Persistence.Seeders;

public static class DataSeeder
{
    public static async Task SeedDataAsync(ApplicationDbContext appContext)
    {
        var especialidades = new List<Especialidad>
        {
            new Especialidad { Nombre = "Dermatología", Descripcion = "Especialista en cuidado de la piel"},
            new Especialidad { Nombre = "Cardiología", Descripcion = "Especialista en problemas al corazón"},
            new Especialidad { Nombre = "Pediatría", Descripcion = "Especialista en medicina para menores"}
        };

        foreach (var especialidad in especialidades)
        {
            bool existe = await appContext.Especialidades.AnyAsync(e => e.Nombre == especialidad.Nombre);
            if (!existe)
            {
                appContext.Especialidades.Add(especialidad);
            }
        }
        await appContext.SaveChangesAsync();

        var cardiologia = await appContext.Especialidades.FirstAsync(e => e.Nombre == "Cardiología");
        var dermatologia = await appContext.Especialidades.FirstAsync(e => e.Nombre == "Dermatología");
        var pediatria = await appContext.Especialidades.FirstAsync(e => e.Nombre == "Pediatría");

        var medicos = new List<Medico>
        {
            new Medico
            {
                NombreCompleto = "Camila Andrea Rojas Fuentes",
                Email = "camila.rojas@saludtotal.test",
                Telefono = "+56 9 8123 4567",
                EspecialidadId = cardiologia.Id
            },
            new Medico
            {
                NombreCompleto = "Javier Ignacio Muñoz Soto",
                Email = "javier.munoz@saludtotal.test",
                Telefono = "+56 9 7234 5678",
                EspecialidadId = pediatria.Id
            },
            new Medico
            {
                NombreCompleto = "Valentina Paz Contreras Díaz",
                Email = "valentina.contreras@saludtotal.test",
                Telefono = "+56 9 6345 6789",
                EspecialidadId = dermatologia.Id
            }
        };

        foreach (var medico in medicos)
        {
            bool existe = await appContext.Medicos.AnyAsync(m => m.Email == medico.Email);
            if (!existe)
            {
                appContext.Medicos.Add(medico);
            }
        }

        var pacientes = new List<Paciente>
        {
            new Paciente
            {
                NombreCompleto = "Matías Alejandro Pérez Vidal",
                Email = "matias.perez@correo.test",
                Telefono = "+56 9 5456 7890",
                FechaNacimiento = new DateOnly(1985, 3, 22)
            },
            new Paciente
            {
                NombreCompleto = "Sofía Antonia González Reyes",
                Email = "sofia.gonzalez@correo.test",
                Telefono = "+56 9 4567 8901",
                FechaNacimiento = new DateOnly(2019, 8, 9)
            },
            new Paciente
            {
                NombreCompleto = "Fernanda Isidora Herrera Castro",
                Email = "fernanda.herrera@correo.test",
                FechaNacimiento = new DateOnly(1998, 11, 30)
            }
        };

        foreach (var paciente in pacientes)
        {
            bool existe = await appContext.Pacientes.AnyAsync(p => p.Email == paciente.Email);
            if (!existe)
            {
                appContext.Pacientes.Add(paciente);
            }
        }

        await appContext.SaveChangesAsync();
    }
}
