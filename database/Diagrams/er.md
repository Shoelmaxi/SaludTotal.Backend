# Diagrama entidad-relación - SaludTotal

Fuente: `database/Scripts/SaludTotal_schema.sql`. Los esquemas SQL (`maestro`, `clinico`, `seguridad`) se indican en el prefijo de cada entidad. Detalle de restricciones e índices en `docs/diccionario-datos.md`.

```mermaid
erDiagram
    maestro_Especialidad ||--o{ maestro_Medico : "tiene"
    maestro_Medico ||--o{ clinico_Cita : "atiende"
    maestro_Paciente ||--o{ clinico_Cita : "solicita"
    maestro_Paciente ||--o| clinico_Expediente : "posee"
    maestro_Medico |o--o| seguridad_Usuario : "accede con"

    maestro_Especialidad {
        int Id PK
        nvarchar100 Nombre UK
        nvarchar500 Descripcion "NULL"
    }

    maestro_Medico {
        int Id PK
        nvarchar150 NombreCompleto
        nvarchar254 Email UK
        nvarchar30 Telefono "NULL"
        int EspecialidadId FK
        nvarchar500 FotoUrl "NULL"
    }

    maestro_Paciente {
        int Id PK
        nvarchar150 NombreCompleto
        nvarchar254 Email UK
        nvarchar30 Telefono "NULL"
        date FechaNacimiento
    }

    clinico_Cita {
        int Id PK
        int MedicoId FK
        int PacienteId FK
        datetime2 FechaRegistro
        nvarchar300 Motivo
        nvarchar10 Estado "CK, token de concurrencia"
        datetime2 FechaCita "UK filtrado con MedicoId y con PacienteId"
    }

    clinico_Expediente {
        int Id PK
        int PacienteId FK, UK
        nvarchar150 Alergias "NULL"
        nvarchar300 MedicamentosActuales "NULL"
        nvarchar_max Notas "NULL"
    }

    seguridad_Usuario {
        int Id PK
        int MedicoId FK, UK "NULL"
        nvarchar_max PasswordHash
        nvarchar15 Rol "CK"
        nvarchar254 NombreUsuario UK
        bit Activo
    }

    seguridad_ClienteApi {
        int Id PK
        nvarchar_max SecretoHash
        datetime2 FechaCreacion
        datetime2 FechaActualizacion "NULL"
        bit Activo
        nvarchar100 ClienteId UK
        nvarchar100 NombreCliente UK
    }
```

## Leyenda

- `PK` clave primaria (todas `int IDENTITY(1,1)`); `FK` clave foránea; `UK` índice único; `"NULL"` columna que admite nulo (el resto es NOT NULL); `CK` restricción CHECK.
- Cardinalidad: `||` exactamente uno, `o|` cero o uno, `o{` cero o muchos.
- Todas las FK son `ON DELETE NO ACTION`: no se puede borrar un registro referenciado.
- `Cita`: índices únicos filtrados `(MedicoId, FechaCita)` y `(PacienteId, FechaCita)` solo para `Estado IN ('Programada','Confirmada')`. `Estado` está restringido a Programada, Cancelada, Confirmada, Completada.
- `Expediente.PacienteId` es único: cada paciente tiene como máximo un expediente.
- `Usuario.MedicoId` es nulo para Admin y obligatorio para Medico (`CK_Usuario_RolMedico`); su índice único es filtrado (`WHERE MedicoId IS NOT NULL`).
- `ClienteApi` no se relaciona con otras tablas: representa a las aplicaciones cliente que piden tokens.
