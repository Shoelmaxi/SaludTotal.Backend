# Diagrama de componentes - SaludTotal

Solución en Clean Architecture con cuatro proyectos. Las flechas del primer diagrama son los `ProjectReference` reales de los `.csproj`.

## Capas y dependencias

```mermaid
flowchart TB
    cliente["Cliente HTTP / Swagger UI"]

    subgraph API["SaludTotal.API"]
        direction TB
        ctrl["Controllers V1: Auth, Especialidades, Medicos, Pacientes, Citas, Expedientes"]
        ex["GlobalExceptionHandler y ProblemDetails"]
        cfg["Configuraciones: JWT Bearer, CORS, Rate limit"]
        sw["Swagger: SwaggerConfiguration y AuthorizeOperationFilter"]
        cli["CliExtensions: aprovisionamiento por CLI"]
    end

    subgraph APP["SaludTotal.Application"]
        direction TB
        svc["Services: Auth, Aprovisionamiento, Especialidad, Medico, Paciente, Cita, Expediente"]
        val["Validators FluentValidation"]
        dto["DTOs Requests y Responses, Mapster"]
        ifz["Interfaces: Services, Repositories, Security, IFileStorage"]
        aex["Exceptions de aplicación y Common: CacheKeys, Paginacion"]
    end

    subgraph DOM["SaludTotal.Domain"]
        direction TB
        ent["Entidades: Especialidad, Medico, Paciente, Cita, Expediente, Usuario, ClienteApi"]
        cons["Constants: EstadosCita y Roles"]
        dex["Exceptions: ReglaNegocioException"]
    end

    subgraph INF["SaludTotal.Infrastructure"]
        direction TB
        ctx["ApplicationDbContext, Configurations Fluent API y Migrations"]
        repo["Repositories EF Core"]
        sec["Seguridad: JwtTokenGenerator, BCryptPasswordHasher, SecretGenerator, UsuarioActual"]
        sto["LocalFileStorage"]
        seed["DataSeeder"]
    end

    cache["IMemoryCache, registrado en Program.cs y usado por EspecialidadService"]
    sql[("SQL Server dbSaludTotal: esquemas maestro, clinico, seguridad")]
    fs[("Sistema de archivos: fotos de médicos")]

    cliente -->|HTTPS JSON| ctrl
    API -->|ProjectReference| APP
    API -->|ProjectReference| INF
    INF -->|ProjectReference| APP
    INF -->|ProjectReference| DOM
    APP -->|ProjectReference| DOM

    svc --> cache
    repo --> ctx
    ctx --> sql
    sto --> fs
    seed --> ctx
```

Notas: `SaludTotal.API` no referencia `Domain` directamente; lo alcanza de forma transitiva. `Domain` no depende de ningún otro proyecto. `Infrastructure` implementa las interfaces definidas en `Application` (inversión de dependencias) y se enlaza en `Program.cs` mediante `AddInfrastructure` y `AddApplication`.

## Responsabilidad de cada capa

- **API**: expone los controllers REST versionados (`api/v1`), aplica autorización por roles (`[Authorize]`), autenticación JWT con verificación de cliente activo en cada request, CORS por configuración, rate limit en el endpoint de token, Swagger con candado Bearer y el `GlobalExceptionHandler` que traduce excepciones a `ProblemDetails` con `errorCode` (400, 401, 403, 404, 409, 500). También aloja el CLI de aprovisionamiento de clientes API y, en Desarrollo, aplica migraciones y el seeder al arrancar.
- **Application**: reglas de negocio y casos de uso en los services; validación con FluentValidation; DTOs de entrada y salida; interfaces (puertos) de repositorios, seguridad y almacenamiento de archivos; excepciones de aplicación (`RecursoNoEncontrado`, `Conflicto`, `AccesoDenegado`, `NoAutenticado`). Depende solo de Domain.
- **Domain**: entidades, constantes (estados de cita, roles) y excepciones de regla de negocio. Sin dependencias externas.
- **Infrastructure**: acceso a datos con EF Core (`ApplicationDbContext`, configuraciones Fluent API, migraciones, repositorios), generación de JWT, hashing de contraseñas con BCrypt, generación de secretos, usuario actual a partir del token, almacenamiento local de archivos y seeding idempotente.

## Flujo de un request autenticado

```mermaid
sequenceDiagram
    autonumber
    actor C as Cliente
    participant JWT as Middleware JWT Bearer
    participant CR as ClienteApiRepository
    participant CT as Controller
    participant SV as Service
    participant RP as Repositorio
    participant DB as SQL Server
    participant EH as GlobalExceptionHandler

    C->>JWT: Request con Authorization Bearer
    JWT->>JWT: Valida firma, emisor, audiencia y expiración
    JWT->>CR: OnTokenValidated: existe ClienteId activo
    CR->>DB: SELECT EXISTS ClienteApi activo
    DB-->>CR: resultado
    alt token inválido o cliente inactivo
        JWT-->>C: 401 No autenticado
    else token válido
        JWT->>CT: Principal con claims
        CT->>CT: Authorize por rol
        alt rol no permitido
            CT-->>C: 403
        else rol permitido
            CT->>SV: Llama al caso de uso
            SV->>SV: Valida request con FluentValidation
            SV->>SV: Autoriza por recurso con IUsuarioActual
            SV->>RP: Consulta o modifica
            RP->>DB: SQL vía EF Core
            DB-->>RP: filas o violación de índice único
            RP-->>SV: resultado
            alt éxito
                SV-->>CT: DTO de respuesta
                CT-->>C: 200 / 201 / 204
            else excepción
                SV--)EH: ValidationException, ReglaNegocio, AccesoDenegado, RecursoNoEncontrado o Conflicto
                EH-->>C: ProblemDetails 400 / 403 / 404 / 409
            end
        end
    end
```

Resumen de salidas de error: 400 para validación (FluentValidation) y reglas de negocio (por ejemplo transición de estado inválida); 403 cuando el médico accede a un recurso ajeno (se responde antes del 404 para no revelar ids); 404 cuando el recurso no existe; 409 ante conflictos de horario o violación de índices únicos (`2601`/`2627`) y ante cambio concurrente del `Estado` de una cita.
