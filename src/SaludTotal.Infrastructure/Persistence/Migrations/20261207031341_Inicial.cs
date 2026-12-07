using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaludTotal.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "clinico");

            migrationBuilder.EnsureSchema(
                name: "seguridad");

            migrationBuilder.EnsureSchema(
                name: "maestro");

            migrationBuilder.CreateTable(
                name: "ClienteApi",
                schema: "seguridad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SecretoHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    ClienteId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NombreCliente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClienteApi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Especialidad",
                schema: "maestro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidad", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Paciente",
                schema: "maestro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCompleto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paciente", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Medico",
                schema: "maestro",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreCompleto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    EspecialidadId = table.Column<int>(type: "int", nullable: false),
                    FotoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Medico_Especialidad_EspecialidadId",
                        column: x => x.EspecialidadId,
                        principalSchema: "maestro",
                        principalTable: "Especialidad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Expediente",
                schema: "clinico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    Alergias = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    MedicamentosActuales = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Notas = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expediente", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expediente_Paciente_PacienteId",
                        column: x => x.PacienteId,
                        principalSchema: "maestro",
                        principalTable: "Paciente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cita",
                schema: "clinico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicoId = table.Column<int>(type: "int", nullable: false),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FechaCita = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cita", x => x.Id);
                    table.CheckConstraint("CK_Cita_Estado", "[Estado] IN ('Programada', 'Cancelada', 'Confirmada', 'Completada')");
                    table.ForeignKey(
                        name: "FK_Cita_Medico_MedicoId",
                        column: x => x.MedicoId,
                        principalSchema: "maestro",
                        principalTable: "Medico",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Cita_Paciente_PacienteId",
                        column: x => x.PacienteId,
                        principalSchema: "maestro",
                        principalTable: "Paciente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                schema: "seguridad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicoId = table.Column<int>(type: "int", nullable: true),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    NombreUsuario = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                    table.CheckConstraint("CK_Usuario_Rol", "[Rol] IN ('Admin', 'Medico')");
                    table.CheckConstraint("CK_Usuario_RolMedico", "([Rol] = 'Medico' AND [MedicoId] IS NOT NULL) OR ([Rol] <> 'Medico' AND [MedicoId] IS NULL)");
                    table.ForeignKey(
                        name: "FK_Usuario_Medico_MedicoId",
                        column: x => x.MedicoId,
                        principalSchema: "maestro",
                        principalTable: "Medico",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cita_MedicoId_FechaCita",
                schema: "clinico",
                table: "Cita",
                columns: new[] { "MedicoId", "FechaCita" },
                unique: true,
                filter: "[Estado] IN ('Programada','Confirmada')");

            migrationBuilder.CreateIndex(
                name: "IX_Cita_PacienteId_FechaCita",
                schema: "clinico",
                table: "Cita",
                columns: new[] { "PacienteId", "FechaCita" },
                unique: true,
                filter: "[Estado] IN ('Programada','Confirmada')");

            migrationBuilder.CreateIndex(
                name: "IX_ClienteApi_ClienteId",
                schema: "seguridad",
                table: "ClienteApi",
                column: "ClienteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ClienteApi_NombreCliente",
                schema: "seguridad",
                table: "ClienteApi",
                column: "NombreCliente",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Especialidad_Nombre",
                schema: "maestro",
                table: "Especialidad",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Expediente_PacienteId",
                schema: "clinico",
                table: "Expediente",
                column: "PacienteId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Medico_Email",
                schema: "maestro",
                table: "Medico",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Medico_EspecialidadId",
                schema: "maestro",
                table: "Medico",
                column: "EspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_Paciente_Email",
                schema: "maestro",
                table: "Paciente",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_MedicoId",
                schema: "seguridad",
                table: "Usuario",
                column: "MedicoId",
                unique: true,
                filter: "[MedicoId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_NombreUsuario",
                schema: "seguridad",
                table: "Usuario",
                column: "NombreUsuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cita",
                schema: "clinico");

            migrationBuilder.DropTable(
                name: "ClienteApi",
                schema: "seguridad");

            migrationBuilder.DropTable(
                name: "Expediente",
                schema: "clinico");

            migrationBuilder.DropTable(
                name: "Usuario",
                schema: "seguridad");

            migrationBuilder.DropTable(
                name: "Paciente",
                schema: "maestro");

            migrationBuilder.DropTable(
                name: "Medico",
                schema: "maestro");

            migrationBuilder.DropTable(
                name: "Especialidad",
                schema: "maestro");
        }
    }
}
