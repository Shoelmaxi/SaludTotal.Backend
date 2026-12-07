using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Infrastructure.Persistence.Configurations;

public class ExpedienteConfiguration : IEntityTypeConfiguration<Expediente>
{
    public void Configure(EntityTypeBuilder<Expediente> builder)
    {
        builder.ToTable("Expediente", "clinico");

        builder.HasKey(e => e.Id);

        builder.HasOne(e => e.Paciente)
        .WithOne()
        .HasForeignKey<Expediente>(e => e.PacienteId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.PacienteId)
        .IsRequired();

        builder.HasIndex(e => e.PacienteId).IsUnique();

        builder.Property(e => e.Alergias)
        .HasMaxLength(150);

        builder.Property(e => e.MedicamentosActuales)
        .HasMaxLength(300);

        builder.Property(e => e.Notas)
        .HasColumnType("nvarchar(max)");
    }

}
