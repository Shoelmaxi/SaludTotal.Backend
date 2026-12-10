IF OBJECT_ID(N'[maestro].[__EFMigrationsHistory]') IS NULL
BEGIN
    IF SCHEMA_ID(N'maestro') IS NULL EXEC(N'CREATE SCHEMA [maestro];');
    CREATE TABLE [maestro].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    IF SCHEMA_ID(N'clinico') IS NULL EXEC(N'CREATE SCHEMA [clinico];');
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    IF SCHEMA_ID(N'seguridad') IS NULL EXEC(N'CREATE SCHEMA [seguridad];');
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    IF SCHEMA_ID(N'maestro') IS NULL EXEC(N'CREATE SCHEMA [maestro];');
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE TABLE [seguridad].[ClienteApi] (
        [Id] int NOT NULL IDENTITY,
        [SecretoHash] nvarchar(max) NOT NULL,
        [FechaCreacion] datetime2 NOT NULL,
        [FechaActualizacion] datetime2 NULL,
        [Activo] bit NOT NULL,
        [ClienteId] nvarchar(100) NOT NULL,
        [NombreCliente] nvarchar(100) NOT NULL,
        CONSTRAINT [PK_ClienteApi] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE TABLE [maestro].[Especialidad] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(100) NOT NULL,
        [Descripcion] nvarchar(500) NULL,
        CONSTRAINT [PK_Especialidad] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE TABLE [maestro].[Paciente] (
        [Id] int NOT NULL IDENTITY,
        [NombreCompleto] nvarchar(150) NOT NULL,
        [Email] nvarchar(254) NOT NULL,
        [Telefono] nvarchar(30) NULL,
        [FechaNacimiento] date NOT NULL,
        CONSTRAINT [PK_Paciente] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE TABLE [maestro].[Medico] (
        [Id] int NOT NULL IDENTITY,
        [NombreCompleto] nvarchar(150) NOT NULL,
        [Email] nvarchar(254) NOT NULL,
        [Telefono] nvarchar(30) NULL,
        [EspecialidadId] int NOT NULL,
        [FotoUrl] nvarchar(500) NULL,
        CONSTRAINT [PK_Medico] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Medico_Especialidad_EspecialidadId] FOREIGN KEY ([EspecialidadId]) REFERENCES [maestro].[Especialidad] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE TABLE [clinico].[Expediente] (
        [Id] int NOT NULL IDENTITY,
        [PacienteId] int NOT NULL,
        [Alergias] nvarchar(150) NULL,
        [MedicamentosActuales] nvarchar(300) NULL,
        [Notas] nvarchar(max) NULL,
        CONSTRAINT [PK_Expediente] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Expediente_Paciente_PacienteId] FOREIGN KEY ([PacienteId]) REFERENCES [maestro].[Paciente] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE TABLE [clinico].[Cita] (
        [Id] int NOT NULL IDENTITY,
        [MedicoId] int NOT NULL,
        [PacienteId] int NOT NULL,
        [FechaRegistro] datetime2 NOT NULL,
        [Motivo] nvarchar(300) NOT NULL,
        [Estado] nvarchar(10) NOT NULL,
        [FechaCita] datetime2 NOT NULL,
        CONSTRAINT [PK_Cita] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Cita_Estado] CHECK ([Estado] IN ('Programada', 'Cancelada', 'Confirmada', 'Completada')),
        CONSTRAINT [FK_Cita_Medico_MedicoId] FOREIGN KEY ([MedicoId]) REFERENCES [maestro].[Medico] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Cita_Paciente_PacienteId] FOREIGN KEY ([PacienteId]) REFERENCES [maestro].[Paciente] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE TABLE [seguridad].[Usuario] (
        [Id] int NOT NULL IDENTITY,
        [MedicoId] int NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [Rol] nvarchar(15) NOT NULL,
        [NombreUsuario] nvarchar(254) NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Usuario] PRIMARY KEY ([Id]),
        CONSTRAINT [CK_Usuario_Rol] CHECK ([Rol] IN ('Admin', 'Medico')),
        CONSTRAINT [CK_Usuario_RolMedico] CHECK (([Rol] = 'Medico' AND [MedicoId] IS NOT NULL) OR ([Rol] <> 'Medico' AND [MedicoId] IS NULL)),
        CONSTRAINT [FK_Usuario_Medico_MedicoId] FOREIGN KEY ([MedicoId]) REFERENCES [maestro].[Medico] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Cita_MedicoId_FechaCita] ON [clinico].[Cita] ([MedicoId], [FechaCita]) WHERE [Estado] IN (''Programada'',''Confirmada'')');
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Cita_PacienteId_FechaCita] ON [clinico].[Cita] ([PacienteId], [FechaCita]) WHERE [Estado] IN (''Programada'',''Confirmada'')');
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ClienteApi_ClienteId] ON [seguridad].[ClienteApi] ([ClienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_ClienteApi_NombreCliente] ON [seguridad].[ClienteApi] ([NombreCliente]);
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Especialidad_Nombre] ON [maestro].[Especialidad] ([Nombre]);
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Expediente_PacienteId] ON [clinico].[Expediente] ([PacienteId]);
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Medico_Email] ON [maestro].[Medico] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE INDEX [IX_Medico_EspecialidadId] ON [maestro].[Medico] ([EspecialidadId]);
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Paciente_Email] ON [maestro].[Paciente] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Usuario_MedicoId] ON [seguridad].[Usuario] ([MedicoId]) WHERE [MedicoId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuario_NombreUsuario] ON [seguridad].[Usuario] ([NombreUsuario]);
END;

IF NOT EXISTS (
    SELECT * FROM [maestro].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261207031341_Inicial'
)
BEGIN
    INSERT INTO [maestro].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261207031341_Inicial', N'10.0.15');
END;

COMMIT;
GO

