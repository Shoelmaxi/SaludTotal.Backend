using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Infrastructure.Persistence.Configurations;

public class EspecialidadConfiguration : IEntityTypeConfiguration<Especialidad>
{
    public void Configure(EntityTypeBuilder<Especialidad> builder)
    {
        builder.ToTable("Especialidad", "maestro");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombre)
        .IsRequired()
        .HasMaxLength(100);

        builder.HasIndex(e => e.Nombre).IsUnique();

        builder.Property(e => e.Descripcion)
        .HasMaxLength(500);

    }
}
