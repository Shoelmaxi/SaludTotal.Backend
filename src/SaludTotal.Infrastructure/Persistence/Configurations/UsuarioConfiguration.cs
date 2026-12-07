using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SaludTotal.Domain.Constants;
using SaludTotal.Domain.Entities;

namespace SaludTotal.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuario", "seguridad", u => 
        {
            u.HasCheckConstraint("CK_Usuario_Rol", $"[Rol] IN ('{Roles.Admin}', '{Roles.Medico}')");
            u.HasCheckConstraint("CK_Usuario_RolMedico", $"([Rol] = '{Roles.Medico}' AND [MedicoId] IS NOT NULL) OR ([Rol] <> '{Roles.Medico}' AND [MedicoId] IS NULL)");
        });

        builder.HasKey(u => u.Id);

        builder.HasOne(u => u.Medico)
        .WithMany()
        .HasForeignKey(u => u.MedicoId)
        .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(u => u.MedicoId)
        .IsUnique()
        .HasFilter("[MedicoId] IS NOT NULL");

        builder.Property(u => u.PasswordHash)
        .IsRequired()
        .HasColumnType("nvarchar(max)");

        builder.Property(u => u.Rol)
        .IsRequired()
        .HasMaxLength(15);

        builder.Property(u => u.NombreUsuario)
        .IsRequired()
        .HasMaxLength(254);

        builder.HasIndex(u => u.NombreUsuario).IsUnique();

        builder.Property(u => u.Activo)
        .IsRequired();
    }
}
