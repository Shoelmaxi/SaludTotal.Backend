using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Infrastructure.Persistence.Configurations;

public class ClienteApiConfiguration : IEntityTypeConfiguration<ClienteApi>
{
    public void Configure(EntityTypeBuilder<ClienteApi> builder)
    {
        builder.ToTable("ClienteApi", "seguridad");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.SecretoHash)
        .IsRequired()
        .HasColumnType("nvarchar(max)");

        builder.Property(c => c.FechaCreacion)
        .IsRequired();

        builder.Property(c => c.FechaActualizacion);

        builder.Property(c => c.Activo)
        .IsRequired();

        builder.Property(c => c.ClienteId)
        .IsRequired()
        .HasMaxLength(100);

        builder.HasIndex(c => c.ClienteId).IsUnique();

        builder.Property(c => c.NombreCliente)
        .IsRequired()
        .HasMaxLength(100);

        builder.HasIndex(c => c.NombreCliente).IsUnique();

    }
}
