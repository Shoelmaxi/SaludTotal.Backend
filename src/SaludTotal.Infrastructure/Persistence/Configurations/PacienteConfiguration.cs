
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Infrastructure.Persistence.Configurations;

public class PacienteConfiguration : IEntityTypeConfiguration<Paciente>
{
    public void Configure(EntityTypeBuilder<Paciente> builder)
    {
        builder.ToTable("Paciente", "maestro");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.NombreCompleto)
        .IsRequired()
        .HasMaxLength(150);

        builder.Property(p => p.Email)
        .IsRequired()
        .HasMaxLength(254);

        builder.HasIndex(p => p.Email).IsUnique();

        builder.Property(p => p.Telefono)
        .HasMaxLength(30);

        builder.Property(p => p.FechaNacimiento)
        .IsRequired();
    }
}
