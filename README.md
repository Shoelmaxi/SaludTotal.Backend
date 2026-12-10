# SaludTotal.Backend

API REST de gestión clínica para la red SaludTotal: especialidades, médicos, pacientes, citas y expedientes. Backend sin frontend, con autenticación en dos niveles (aplicación consumidora + usuario), autorización por rol y por recurso, y contrato de errores uniforme (ProblemDetails). Swagger UI es el contrato ejecutable.

## 1. Stack

| Componente | Versión (según los .csproj) |
|---|---|
| Framework | ASP.NET Core sobre .NET 10 (`net10.0`), C# |
| Persistencia | SQL Server (base `dbSaludTotal`), `Microsoft.EntityFrameworkCore.SqlServer` 10.0.15 |
| Autenticación | `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.15, `Microsoft.IdentityModel.JsonWebTokens` 8.25.0 |
| Hash de contraseñas y claves | `BCrypt.Net-Next` 4.2.0 |
| Validación | `FluentValidation` 12.2.0 |
| Mapeo | `Mapster` 10.0.14 |
| Documentación | `Swashbuckle.AspNetCore` 11.0.1 |
| Herramientas EF | `Microsoft.EntityFrameworkCore.Design` 10.0.15 |

## 2. Estructura del repositorio

```
SaludTotal.Backend/
  SaludTotal.Backend.sln
  src/
    SaludTotal.API/              Presentación HTTP
    SaludTotal.Application/      Casos de uso
    SaludTotal.Domain/           Modelo de negocio
    SaludTotal.Infrastructure/   Persistencia y seguridad
  database/
    Scripts/                     Script SQL idempotente del esquema
    Diagrams/                    Diagrama ER y de componentes
  docs/                          OpenAPI JSON y diccionario de datos
  README.md
```

Referencias entre proyectos: API -> Application, Infrastructure; Application -> Domain; Infrastructure -> Application, Domain; Domain sin referencias.

| Proyecto | Responsabilidad |
|---|---|
| `SaludTotal.API` | Controllers versionados (`Controllers/V1`), middleware de excepciones (`Middlewares/GlobalExceptionHandler.cs`), configuración de JWT, CORS y rate limit (`Configurations/`), Swagger (`Swagger/`), comandos CLI de aprovisionamiento (`Extensions/CliExtensions.cs`). |
| `SaludTotal.Application` | Servicios de negocio, interfaces de servicios, repositorios y seguridad, DTOs, validadores FluentValidation, excepciones controladas y paginación. No depende de EF Core. |
| `SaludTotal.Domain` | Entidades sin atributos, constantes (`Roles`, `EstadosCita`) y `ExceptionManager` (base de errores con `errorCode`). Sin dependencias. |
| `SaludTotal.Infrastructure` | `ApplicationDbContext`, configuraciones Fluent API, repositorios, migraciones, seeder, emisión de JWT, hashing, generador de claves y almacenamiento local de fotos. Único proyecto que accede a SQL Server. |

## 3. Requisitos y configuración

Requisitos: SDK de .NET 10, Docker (para SQL Server) y la herramienta `dotnet-ef` si se quieren generar migraciones.

### SQL Server en Docker

```bash
docker start saludtotal-sql
```

Si el contenedor `saludtotal-sql` no existe, créalo con la imagen oficial de SQL Server 2022 (`mcr.microsoft.com/mssql/server:2022-latest`), exponiendo el puerto 1433 y definiendo `ACCEPT_EULA=Y` y `MSSQL_SA_PASSWORD=<tu-contraseña>`.

### Secretos (no se versionan)

La cadena de conexión y la clave de firma JWT se configuran fuera del repositorio con user-secrets (el proyecto API define `UserSecretsId`):

```bash
dotnet user-secrets set "ConnectionStrings:SaludTotal" "Server=localhost,1433;Database=dbSaludTotal;User Id=sa;Password=<PASSWORD>;TrustServerCertificate=True" --project src/SaludTotal.API
dotnet user-secrets set "Jwt:SigningKey" "<clave-aleatoria-larga-distinta-de-toda-clientKey>" --project src/SaludTotal.API
```

### Secciones de `appsettings.json`

| Sección | Claves | Valor en el repositorio |
|---|---|---|
| `Jwt` | `Issuer`, `Audience`, `ExpiracionMinutos`, `SigningKey` | `SaludTotal.API`, `SaludTotal.Clientes`, `30`; `SigningKey` solo por secretos |
| `Cors` | `OrigenesPermitidos` (lista de orígenes explícitos) | `[]` en `appsettings.json`; `["http://localhost:4200"]` en `appsettings.Development.json` |
| `ConnectionStrings` | `SaludTotal` | solo por secretos |
| `Storage` | `RootPath` (carpeta de fotos de médicos; por defecto `storage`, ignorada por git) | opcional |

### Migraciones

- Al arrancar en entorno `Development`, la API aplica las migraciones (`Database.MigrateAsync`) y ejecuta el seeder idempotente. En otros entornos no migra: usar el script SQL.
- Tabla de historial de EF Core ubicada en `maestro.__EFMigrationsHistory`.
- Alternativa sin EF: ejecutar `database/Scripts/SaludTotal_schema.sql` (idempotente) sobre la base `dbSaludTotal`.
- Nueva migración: `dotnet ef migrations add <Nombre> --project src/SaludTotal.Infrastructure --startup-project src/SaludTotal.API`.

### Ejecución

```bash
dotnet run --project src/SaludTotal.API
```

Con el perfil por defecto (`launchSettings.json`, entorno Development) la API escucha en `http://localhost:5191` (perfil `https`: `https://localhost:7074`). Swagger UI solo se expone en Development: `http://localhost:5191/swagger`.

Datos semilla (seeder): especialidades Dermatología, Cardiología y Pediatría; tres médicos y tres pacientes ficticios (dominios `.test`). El seeder no crea usuarios: los médicos semilla no tienen cuenta y el primer Admin se crea por CLI.

## 4. Flujo de autenticación

1. **Aprovisionar un cliente API** (CLI; se ejecuta en lugar de levantar el servidor):

   ```bash
   dotnet run --project src/SaludTotal.API -- crear-cliente <nombre>
   ```

   Imprime `clientId` y `clientKey`. La clave se muestra una sola vez; en BD solo queda su hash.

2. **Crear un administrador**:

   ```bash
   dotnet run --project src/SaludTotal.API -- crear-admin <nombreUsuario>
   ```

   Pide la contraseña por consola (se valida; error `PASSWORD_INVALIDA` si no cumple la regla). Las cuentas de médico se crean al registrar un médico (`POST /api/v1/medicos`, campo `password`; el nombre de usuario es el email).

3. **Pedir token**: `POST /api/v1/auth/token` (sin JWT previo):

   ```json
   {
     "clientId": "<clientId>",
     "clientKey": "<clientKey>",
     "nombreUsuario": "<usuario>",
     "password": "<contraseña>"
   }
   ```

   Responde `accessToken`, `tokenType` (Bearer) y `expiresIn` (segundos).

4. **Swagger**: ejecutar el endpoint de token, copiar `accessToken`, pulsar **Authorize** y pegarlo (sin escribir `Bearer`).

Detalles:

- JWT HS256, vigencia de 30 minutos (`Jwt:ExpiracionMinutos`), sin tolerancia de reloj; se validan firma, emisor, audiencia y expiración. Incluye claim `medico_id` para usuarios médico.
- Rate limit del endpoint de token: 5 solicitudes por minuto por IP (ventana fija); excedido devuelve 429 con `Retry-After`.
- Un único 401 ante cualquier credencial inválida (no se revela cuál falló).
- El cliente se verifica como activo en cada request protegida.
- Rotar clave: `-- rotar-cliente <clientId>` (la clave anterior deja de emitir tokens). Desactivar/activar: `-- desactivar-cliente <clientId>` / `-- activar-cliente <clientId>`; desactivar invalida de inmediato los tokens ya emitidos.

## 5. Endpoints (prefijo `/api/v1`)

Fuera del prefijo: `GET /health` (anónimo) verifica la conexión a la base de datos y responde `Healthy` (200) o `Unhealthy` (503).

| Método | Ruta | Roles | Descripción |
|---|---|---|---|
| POST | `/auth/token` | Anónimo (rate limit) | Emite el JWT |
| GET | `/especialidades` | Admin | Lista de especialidades (con caché de 60 s) |
| GET | `/especialidades/{id}` | Admin | Detalle con médicos asociados |
| POST | `/especialidades` | Admin | Crea |
| PUT | `/especialidades/{id}` | Admin | Reemplazo completo |
| DELETE | `/especialidades/{id}` | Admin | Borra; 409 si tiene médicos |
| GET | `/medicos` | Admin | Lista paginada; filtros `especialidadId` y búsqueda por nombre |
| GET | `/medicos/{id}` | Admin, Medico | Detalle (médico: solo el propio) |
| GET | `/medicos/{id}/foto` | Admin, Medico | Descarga la foto (médico: solo la propia) |
| PUT | `/medicos/{id}/foto` | Admin | Sube foto (`multipart/form-data`, JPEG/PNG, máx. 2 MB) |
| POST | `/medicos` | Admin | Crea médico y su cuenta de usuario |
| PUT | `/medicos/{id}` | Admin | Reemplazo completo |
| DELETE | `/medicos/{id}` | Admin | Borra; 409 si tiene citas |
| GET | `/pacientes` | Admin | Lista paginada; búsqueda por nombre o email |
| GET | `/pacientes/{id}` | Admin | Detalle |
| POST | `/pacientes` | Admin | Crea |
| PUT | `/pacientes/{id}` | Admin | Reemplazo completo |
| DELETE | `/pacientes/{id}` | Admin | Borra; 409 si tiene citas o expediente |
| GET | `/citas` | Admin | Lista paginada con filtros |
| GET | `/citas/{id}` | Admin, Medico | Detalle (médico: solo sus citas) |
| GET | `/citas/medico/{medicoId}?fechaInicio&fechaFin` | Admin, Medico | Citas de un médico en un rango (médico: solo las suyas) |
| POST | `/citas` | Admin | Reserva (estado inicial Programada) |
| PUT | `/citas/{id}` | Admin | Reprograma (solo citas Programadas) |
| PATCH | `/citas/{id}/estado` | Admin, Medico | Cambia estado según transiciones válidas |
| GET | `/expedientes/paciente/{pacienteId}` | Admin, Medico | Expediente del paciente |
| PUT | `/expedientes/paciente/{pacienteId}` | Admin, Medico | Crea (201) o actualiza (204) |

El contrato completo está en `docs/openapi.json`.

## 6. Matriz de roles

| Recurso | Admin | Medico |
|---|---|---|
| Especialidades | CRUD | Sin acceso |
| Médicos | CRUD y foto | Solo su perfil y su foto |
| Pacientes | CRUD | Sin acceso |
| Citas | Listar, ver, crear, reprogramar, cambiar estado | Ver y cambiar estado solo de sus citas; consultar las suyas por rango |
| Expedientes | Ver y crear/actualizar de cualquier paciente | Solo de pacientes con al menos una cita suya no cancelada |
| Aprovisionamiento de clientes | CLI (acceso a la máquina) | No aplica |

Autorización por recurso: además del rol, el servicio valida la propiedad usando `IUsuarioActual` (claim `medico_id`). Un médico que accede a un recurso ajeno recibe `403 ACCESO_DENEGADO`, y también si el recurso no existe, para no revelar ids. Sin token o token inválido: 401. Rol insuficiente: 403.

## 7. Reglas de negocio y errores

Formato de error: `application/problem+json` (ProblemDetails) con `type`, `title`, `status`, `detail`, `instance`, `errorCode`, `traceId` y, en validaciones, `errors` por campo. Se centraliza en `GlobalExceptionHandler` y `UseStatusCodePages` (los 401/403/429 vacíos también salen como ProblemDetails). No se exponen stack traces fuera de Development.

| HTTP | Origen | errorCode |
|---|---|---|
| 400 | Validación FluentValidation | `VALIDATION_ERROR` |
| 400 | Regla de negocio | `TRANSICION_INVALIDA`, `CITA_NO_REPROGRAMABLE`, `PASSWORD_INVALIDA` |
| 400 / 401 / 403 / 404 / 413 / 415 / 429 / 503 | Sin excepción de dominio (framework) | `BAD_REQUEST`, `UNAUTHORIZED`, `FORBIDDEN`, `NOT_FOUND`, `PAYLOAD_TOO_LARGE`, `UNSUPPORTED_MEDIA_TYPE`, `TOO_MANY_REQUESTS`, `SERVICE_UNAVAILABLE` |
| 403 | Acceso por recurso | `ACCESO_DENEGADO` |
| 413 | Foto sobre 2 MB / cuerpo sobre 3 MB | `FOTO_DEMASIADO_GRANDE`, `PAYLOAD_TOO_LARGE` |
| 415 | Foto que no es JPEG/PNG / `Content-Type` no admitido | `FORMATO_FOTO_NO_SOPORTADO`, `UNSUPPORTED_MEDIA_TYPE` |
| 499 | Cliente cerró la conexión (`CancellationToken`) | Sin cuerpo; se registra como información, no como error |
| 404 | No encontrado | `CITA_NO_ENCONTRADA`, `CLIENTE_NO_ENCONTRADO`, `ESPECIALIDAD_NO_ENCONTRADA`, `EXPEDIENTE_NO_ENCONTRADO`, `FOTO_NO_ENCONTRADA`, `MEDICO_NO_ENCONTRADO`, `PACIENTE_NO_ENCONTRADO` |
| 409 | Duplicados | `CLIENTE_EXISTENTE`, `ESPECIALIDAD_EXISTENTE`, `MEDICO_EMAIL_EXISTENTE`, `PACIENTE_EMAIL_EXISTENTE`, `USUARIO_EXISTENTE` |
| 409 | Dependencias | `MEDICO_ASOCIADO` (especialidad con médicos), `MEDICO_CON_CITAS`, `PACIENTE_CON_CITAS`, `PACIENTE_CON_EXPEDIENTE` |
| 409 | Citas y concurrencia | `CITA_HORARIO_OCUPADO`, `CITA_PACIENTE_OCUPADO`, `CITA_MODIFICADA`, `EXPEDIENTE_MODIFICADO` |
| 500 | Error inesperado | `INTERNAL_ERROR` |

Reglas clave:

- **Choque de citas**: un médico o paciente no puede tener dos citas activas (Programada o Confirmada) en el mismo instante exacto. Se comprueba con `ExistsAsync` y además lo garantiza un índice único filtrado por médico+fecha y otro por paciente+fecha (`Estado IN ('Programada','Confirmada')`), por lo que la carrera concurrente también termina en 409.
- **Transiciones** (`EstadosCita.PuedeCambiar`): Programada -> Confirmada o Cancelada; Confirmada -> Completada o Cancelada; Completada y Cancelada son terminales. Solo se reprograman citas Programadas. No hay borrado físico de citas: se cancelan.
- **Concurrencia en citas**: `Estado` es token de concurrencia; un cambio simultáneo responde 409 `CITA_MODIFICADA`.
- **Paginación**: `pagina` desde 1, `tamanoPagina` por defecto 10, máximo 100 (mayor es 400); respuesta con total, página, tamaño e ítems; orden estable (orden de negocio + `Id`).
- **Borrado**: bloqueado con 409 si hay dependencias (especialidad con médicos, médico con citas, paciente con citas o expediente). Los expedientes no se borran.
- **Fotos**: JPEG o PNG validados por firma de bytes, máx. 2 MB, nombre generado (GUID), almacenadas en disco fuera de rutas ejecutables; en BD solo la referencia.
- **Validación**: orden de comprobación 403 -> 400 -> 404 -> 409 -> guardado.

## 8. Matriz curso -> código

| Tema del curso | Dónde se aplica |
|---|---|
| Program.cs y estructura de directorios | `src/SaludTotal.API/Program.cs`; cuatro proyectos en `src/` |
| SQL Server en Docker | contenedor `saludtotal-sql` (sección 3); cadena en user-secrets |
| Modelo, DbContext y cadena de conexión | `src/SaludTotal.Domain/Entities/`, `src/SaludTotal.Infrastructure/Persistence/Context/ApplicationDbContext.cs`, `src/SaludTotal.Infrastructure/DependencyInjection.cs` |
| Migraciones | `src/SaludTotal.Infrastructure/Persistence/Migrations/`, `database/Scripts/SaludTotal_schema.sql` |
| Patrón repositorio | `src/SaludTotal.Application/Interfaces/Repositories/`, `src/SaludTotal.Infrastructure/Persistence/Repositories/` |
| DTOs | `src/SaludTotal.Application/DTOs/Requests/`, `src/SaludTotal.Application/DTOs/Responses/` |
| Mapster (en lugar de AutoMapper) | `src/SaludTotal.Application/Services/MedicoService.cs`, `PacienteService.cs`, `EspecialidadService.cs`, `ExpedienteService.cs` |
| Controladores CRUD y 404 | `src/SaludTotal.API/Controllers/V1/`, `src/SaludTotal.Application/Exceptions/RecursoNoEncontradoException.cs` |
| Login y JWT | `src/SaludTotal.Infrastructure/Security/Authentication/JwtTokenGenerator.cs`, `src/SaludTotal.Application/Services/AuthService.cs`, `src/SaludTotal.API/Controllers/V1/AuthController.cs` |
| Usuarios, roles y hash de contraseña | `src/SaludTotal.Domain/Entities/Usuario.cs`, `src/SaludTotal.Domain/Constants/Roles.cs`, `src/SaludTotal.Infrastructure/Security/Hashing/BCryptPasswordHasher.cs` |
| Endpoints públicos y privados | `[Authorize]` / `[AllowAnonymous]` en `src/SaludTotal.API/Controllers/V1/` |
| CORS | `src/SaludTotal.API/Configurations/CorsConfiguration.cs`, sección `Cors` de `appsettings*.json` |
| Autenticación en Swagger | `src/SaludTotal.API/Swagger/SwaggerConfiguration.cs`, `AuthorizeOperationFilter.cs` |
| Caché | `src/SaludTotal.Application/Services/EspecialidadService.cs`, `src/SaludTotal.Application/Common/CacheKeys.cs` |
| Versionamiento de API | prefijo `api/v1` en `src/SaludTotal.API/Controllers/V1/` (versión en la ruta, sin paquete de versionado) |
| Subida de imágenes | `src/SaludTotal.Infrastructure/Services/Storage/LocalFileStorage.cs`, `src/SaludTotal.Application/Common/ArchivosPermitidos.cs`, `PUT /medicos/{id}/foto` |
| Seeding | `src/SaludTotal.Infrastructure/Persistence/Seeders/DataSeeder.cs` |
| Paginación | `src/SaludTotal.Application/Common/Paginacion.cs`, `src/SaludTotal.Application/DTOs/Common/PagedResult.cs` |
| CLI por argumentos | `src/SaludTotal.API/Extensions/CliExtensions.cs` |
| Clean Architecture (4 proyectos) | `src/` completo y archivos `DependencyInjection.cs` de Application e Infrastructure |
| ProblemDetails y manejo de errores | `src/SaludTotal.API/Middlewares/GlobalExceptionHandler.cs`, `src/SaludTotal.Domain/Exceptions/ExceptionManager.cs`, `Program.cs` |
| FluentValidation | `src/SaludTotal.Application/Validators/` |
| Options Pattern | `src/SaludTotal.Infrastructure/Options/JwtOptions.cs` |
| Rate limiting | `src/SaludTotal.API/Configurations/RateLimitConfiguration.cs` |

## 9. Limitaciones conocidas

- Los expedientes usan "última escritura gana": no hay token de concurrencia (requeriría una migración con `RowVersion`). El código `EXPEDIENTE_MODIFICADO` existe solo para el caso de creación simultánea.
- Rotar la clave de un cliente no revoca los tokens ya emitidos; viven hasta expirar (30 min). Para cortar de inmediato hay que desactivar el cliente.
- Migración automática y Swagger solo en Development; en otros entornos se aplica el script SQL.
- Los médicos semilla no tienen cuenta de usuario; las cuentas se crean al registrar un médico.
- Las fotos se guardan en disco local (`Storage:RootPath`), no en almacenamiento compartido.

## 10. Entregables

| Entregable | Ubicación |
|---|---|
| Script SQL del esquema (idempotente) | `database/Scripts/SaludTotal_schema.sql` |
| Documento OpenAPI (26 endpoints) | `docs/openapi.json` |
| Diccionario de datos y justificación de restricciones | `docs/diccionario-datos.md` |
| Diagrama entidad-relación | `database/Diagrams/er.png` (imagen), `er.svg` y `er.md` (fuente Mermaid) |
| Diagrama de componentes | `database/Diagrams/componentes.md` (fuente Mermaid), `componentes-capas.svg` y `componentes-secuencia.svg` |
| Migraciones EF Core | `src/SaludTotal.Infrastructure/Persistence/Migrations/` |
