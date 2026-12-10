using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaludTotal.Domain.Constants;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Infrastructure.Persistence.Configurations;

public class CitaConfiguration : IEntityTypeConfiguration<Cita>
{
    public void Configure(EntityTypeBuilder<Cita> builder)
    {
        builder.ToTable("Cita", "clinico", c => c.HasCheckConstraint("CK_Cita_Estado", $"[Estado] IN ('{EstadosCita.Programada}', '{EstadosCita.Cancelada}', '{EstadosCita.Confirmada}', '{EstadosCita.Completada}')"));

        builder.HasKey(c => c.Id);

        builder.HasOne(c => c.Medico)
        .WithMany()
        .HasForeignKey(c => c.MedicoId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => new { c.MedicoId, c.FechaCita})
        .IsUnique()
        .HasFilter($"[Estado] IN ('{EstadosCita.Programada}','{EstadosCita.Confirmada}')");

        builder.HasOne(c => c.Paciente)
        .WithMany()
        .HasForeignKey(c => c.PacienteId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => new { c.PacienteId, c.FechaCita})
        .IsUnique()
        .HasFilter($"[Estado] IN ('{EstadosCita.Programada}','{EstadosCita.Confirmada}')");


        builder.Property(c => c.FechaRegistro)
        .IsRequired();

        builder.Property(c => c.Motivo)
        .IsRequired()
        .HasMaxLength(300);

        builder.Property(c => c.Estado)
        .IsRequired()
        .HasMaxLength(10)
        .IsConcurrencyToken();

        builder.Property(c => c.FechaCita)
        .IsRequired();

    }
}
