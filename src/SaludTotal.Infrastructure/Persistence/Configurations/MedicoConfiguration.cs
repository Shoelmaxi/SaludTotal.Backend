using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Infrastructure.Persistence.Configurations;

public class MedicoConfiguration : IEntityTypeConfiguration<Medico>
{
    public void Configure(EntityTypeBuilder<Medico> builder)
    {
        builder.ToTable("Medico", "maestro");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.NombreCompleto)
        .IsRequired()
        .HasMaxLength(150);

        builder.Property(m => m.Email)
        .IsRequired()
        .HasMaxLength(254);

        builder.HasIndex(m => m.Email).IsUnique();

        builder.Property(m => m.Telefono)
        .HasMaxLength(30);

        builder.HasOne(m => m.Especialidad)
        .WithMany()
        .HasForeignKey(m => m.EspecialidadId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.Property(m => m.FotoUrl)
        .HasMaxLength(500);
    }

}
