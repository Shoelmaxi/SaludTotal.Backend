# Diccionario de datos - SaludTotal

Base de datos `dbSaludTotal` (SQL Server 2022). Fuente: `database/Scripts/SaludTotal_schema.sql` (script idempotente generado por EF Core a partir de la migración `20261207031341_Inicial`) y la configuración Fluent API en `src/SaludTotal.Infrastructure/Persistence/Configurations`.

Esquemas: `maestro` (datos maestros), `clinico` (operación clínica) y `seguridad` (clientes API y usuarios). La tabla de control de migraciones `maestro.__EFMigrationsHistory` es administrada por EF Core y no forma parte del modelo de negocio.

Convenciones generales: todas las PK son `int IDENTITY(1,1)`. Ninguna columna declara valor por defecto (la columna Default es `-` en todas). Todas las FK usan `ON DELETE NO ACTION` (equivalente a `Restrict` en EF), de modo que no se puede eliminar un registro referenciado.

---

## Esquema `maestro`

### maestro.Especialidad

Catálogo de especialidades médicas. Cada médico pertenece a exactamente una especialidad.

| Columna | Tipo SQL | Nulo | Default | Descripción |
|---|---|---|---|---|
| Id | int IDENTITY | No | - | Identificador de la especialidad. |
| Nombre | nvarchar(100) | No | - | Nombre de la especialidad (único). |
| Descripcion | nvarchar(500) | Sí | - | Descripción opcional. |

- PK: `PK_Especialidad` (`Id`).
- FKs: ninguna.
- Índices únicos: `IX_Especialidad_Nombre` (`Nombre`).
- CHECK: ninguno.
- Token de concurrencia: ninguno.

### maestro.Medico

Profesionales de la salud que atienden citas. Referencian su especialidad y pueden tener un usuario de acceso.

| Columna | Tipo SQL | Nulo | Default | Descripción |
|---|---|---|---|---|
| Id | int IDENTITY | No | - | Identificador del médico. |
| NombreCompleto | nvarchar(150) | No | - | Nombre completo. |
| Email | nvarchar(254) | No | - | Correo electrónico (único). |
| Telefono | nvarchar(30) | Sí | - | Teléfono de contacto opcional. |
| EspecialidadId | int | No | - | Especialidad del médico. |
| FotoUrl | nvarchar(500) | Sí | - | Ruta o URL de la foto del médico (archivo almacenado en el sistema de archivos). |

- PK: `PK_Medico` (`Id`).
- FKs: `FK_Medico_Especialidad_EspecialidadId` (`EspecialidadId` -> `maestro.Especialidad.Id`, ON DELETE NO ACTION).
- Índices únicos: `IX_Medico_Email` (`Email`).
- Otros índices: `IX_Medico_EspecialidadId` (`EspecialidadId`, no único, soporta la FK).
- CHECK: ninguno.
- Token de concurrencia: ninguno.

### maestro.Paciente

Pacientes de la red de clínicas.

| Columna | Tipo SQL | Nulo | Default | Descripción |
|---|---|---|---|---|
| Id | int IDENTITY | No | - | Identificador del paciente. |
| NombreCompleto | nvarchar(150) | No | - | Nombre completo. |
| Email | nvarchar(254) | No | - | Correo electrónico (único). |
| Telefono | nvarchar(30) | Sí | - | Teléfono de contacto opcional. |
| FechaNacimiento | date | No | - | Fecha de nacimiento (la validación de que no sea futura se aplica en la capa Application). |

- PK: `PK_Paciente` (`Id`).
- FKs: ninguna.
- Índices únicos: `IX_Paciente_Email` (`Email`).
- CHECK: ninguno.
- Token de concurrencia: ninguno.

### maestro.__EFMigrationsHistory

Tabla técnica de EF Core (historial de migraciones aplicadas).

| Columna | Tipo SQL | Nulo | Default | Descripción |
|---|---|---|---|---|
| MigrationId | nvarchar(150) | No | - | Identificador de la migración. |
| ProductVersion | nvarchar(32) | No | - | Versión de EF Core que la aplicó. |

- PK: `PK___EFMigrationsHistory` (`MigrationId`). Sin FKs, índices únicos adicionales, CHECK ni token de concurrencia.

---

## Esquema `clinico`

### clinico.Cita

Cita médica entre un médico y un paciente en una fecha y hora, con un estado de ciclo de vida.

| Columna | Tipo SQL | Nulo | Default | Descripción |
|---|---|---|---|---|
| Id | int IDENTITY | No | - | Identificador de la cita. |
| MedicoId | int | No | - | Medico que atiende. |
| PacienteId | int | No | - | Paciente atendido. |
| FechaRegistro | datetime2 | No | - | Fecha y hora (UTC) en que se registro la cita; la asigna la aplicación. |
| Motivo | nvarchar(300) | No | - | Motivo de la consulta. |
| Estado | nvarchar(10) | No | - | Estado: Programada, Cancelada, Confirmada o Completada. |
| FechaCita | datetime2 | No | - | Fecha y hora programadas de la cita. |

- PK: `PK_Cita` (`Id`).
- FKs:
  - `FK_Cita_Medico_MedicoId` (`MedicoId` -> `maestro.Medico.Id`, ON DELETE NO ACTION).
  - `FK_Cita_Paciente_PacienteId` (`PacienteId` -> `maestro.Paciente.Id`, ON DELETE NO ACTION).
- Índices únicos (filtrados):
  - `IX_Cita_MedicoId_FechaCita` (`MedicoId`, `FechaCita`) WHERE `[Estado] IN ('Programada','Confirmada')`. Impide que un médico tenga dos citas activas a la misma hora, incluso ante concurrencia.
  - `IX_Cita_PacienteId_FechaCita` (`PacienteId`, `FechaCita`) WHERE `[Estado] IN ('Programada','Confirmada')`. Impide que un paciente tenga dos citas activas a la misma hora. Las citas Canceladas y Completadas quedan fuera del filtro, por lo que liberan el horario.
- CHECK: `CK_Cita_Estado`: `[Estado] IN ('Programada', 'Cancelada', 'Confirmada', 'Completada')`.
- Token de concurrencia: `Estado` (`IsConcurrencyToken` en EF; no es una columna `rowversion`). El UPDATE incluye `WHERE Estado = <valor leido>`; si otra transacción cambio el estado afecta 0 filas y EF lanza `DbUpdateConcurrencyException`.

### clinico.Expediente

Expediente clínico básico de un paciente. Relación 1 a 0..1 con Paciente.

| Columna | Tipo SQL | Nulo | Default | Descripción |
|---|---|---|---|---|
| Id | int IDENTITY | No | - | Identificador del expediente. |
| PacienteId | int | No | - | Paciente dueño del expediente. |
| Alergias | nvarchar(150) | Sí | - | Alergias conocidas. |
| MedicamentosActuales | nvarchar(300) | Sí | - | Medicamentos que toma actualmente. |
| Notas | nvarchar(max) | Sí | - | Notas clínicas libres. |

- PK: `PK_Expediente` (`Id`).
- FKs: `FK_Expediente_Paciente_PacienteId` (`PacienteId` -> `maestro.Paciente.Id`, ON DELETE NO ACTION).
- Índices únicos: `IX_Expediente_PacienteId` (`PacienteId`), garantiza un único expediente por paciente.
- CHECK: ninguno.
- Token de concurrencia: ninguno.

---

## Esquema `seguridad`

### seguridad.ClienteApi

Clientes de aplicación (credenciales dinámicas client_id / secreto) autorizados a solicitar tokens JWT. Se aprovisionan por CLI; el secreto solo se guarda como hash.

| Columna | Tipo SQL | Nulo | Default | Descripción |
|---|---|---|---|---|
| Id | int IDENTITY | No | - | Identificador del cliente. |
| SecretoHash | nvarchar(max) | No | - | Hash del secreto del cliente (nunca el secreto en claro). |
| FechaCreacion | datetime2 | No | - | Fecha de creación. |
| FechaActualizacion | datetime2 | Sí | - | Fecha de la última actualización (por ejemplo, rotación del secreto). |
| Activo | bit | No | - | Indica si el cliente puede autenticarse; se verifica en cada request. |
| ClienteId | nvarchar(100) | No | - | Identificador público del cliente (único). |
| NombreCliente | nvarchar(100) | No | - | Nombre descriptivo del cliente (único). |

- PK: `PK_ClienteApi` (`Id`).
- FKs: ninguna.
- Índices únicos: `IX_ClienteApi_ClienteId` (`ClienteId`); `IX_ClienteApi_NombreCliente` (`NombreCliente`).
- CHECK: ninguno.
- Token de concurrencia: ninguno.

### seguridad.Usuario

Usuarios que inician sesión con rol Admin o Medico. Un usuario con rol Medico se vincula a su registro de médico.

| Columna | Tipo SQL | Nulo | Default | Descripción |
|---|---|---|---|---|
| Id | int IDENTITY | No | - | Identificador del usuario. |
| MedicoId | int | Sí | - | Médico asociado; obligatorio si el rol es Medico y nulo si es Admin. |
| PasswordHash | nvarchar(max) | No | - | Hash de la contraseña (nunca en claro). |
| Rol | nvarchar(15) | No | - | Rol: Admin o Medico. |
| NombreUsuario | nvarchar(254) | No | - | Nombre de usuario (único). |
| Activo | bit | No | - | Indica si el usuario puede iniciar sesión. |

- PK: `PK_Usuario` (`Id`).
- FKs: `FK_Usuario_Medico_MedicoId` (`MedicoId` -> `maestro.Medico.Id`, ON DELETE NO ACTION).
- Índices únicos:
  - `IX_Usuario_NombreUsuario` (`NombreUsuario`).
  - `IX_Usuario_MedicoId` (`MedicoId`) WHERE `[MedicoId] IS NOT NULL` (filtrado: un médico tiene a lo sumo un usuario; permite varios Admin con `MedicoId` nulo).
- CHECK:
  - `CK_Usuario_Rol`: `[Rol] IN ('Admin', 'Medico')`.
  - `CK_Usuario_RolMedico`: `([Rol] = 'Medico' AND [MedicoId] IS NOT NULL) OR ([Rol] <> 'Medico' AND [MedicoId] IS NULL)`.
- Token de concurrencia: ninguno.
