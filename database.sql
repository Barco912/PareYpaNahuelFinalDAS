-- ============================================================================
-- SISTEMA DE LIQUIDACIÓN DE SUELDOS — INFUSIONES DEL LITORAL S.A.
-- Materia: Desarrollo y Arquitectura de Software (Trabajo Final)
-- Motor: Microsoft SQL Server
-- ============================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'LiquidacionSueldosDB')
BEGIN
    CREATE DATABASE LiquidacionSueldosDB;
END
GO

USE LiquidacionSueldosDB;
GO

IF OBJECT_ID(N'dbo.LiquidacionDetalles', N'U') IS NOT NULL DROP TABLE dbo.LiquidacionDetalles;
IF OBJECT_ID(N'dbo.Liquidaciones', N'U') IS NOT NULL DROP TABLE dbo.Liquidaciones;
IF OBJECT_ID(N'dbo.RegistrosAsistencia', N'U') IS NOT NULL DROP TABLE dbo.RegistrosAsistencia;
IF OBJECT_ID(N'dbo.EmpleadoConceptos', N'U') IS NOT NULL DROP TABLE dbo.EmpleadoConceptos;
IF OBJECT_ID(N'dbo.ConceptosSalariales', N'U') IS NOT NULL DROP TABLE dbo.ConceptosSalariales;
IF OBJECT_ID(N'dbo.Feriados', N'U') IS NOT NULL DROP TABLE dbo.Feriados;
IF OBJECT_ID(N'dbo.Empleados', N'U') IS NOT NULL DROP TABLE dbo.Empleados;
IF OBJECT_ID(N'dbo.Roles', N'U') IS NOT NULL DROP TABLE dbo.Roles;
IF OBJECT_ID(N'dbo.Areas', N'U') IS NOT NULL DROP TABLE dbo.Areas;
GO

CREATE TABLE dbo.Areas (
    Id          INT IDENTITY(1,1) NOT NULL,
    Nombre      NVARCHAR(100)     NOT NULL,
    Descripcion NVARCHAR(250)     NOT NULL CONSTRAINT DF_Areas_Descripcion DEFAULT N'',
    Activo      BIT               NOT NULL CONSTRAINT DF_Areas_Activo DEFAULT 1,

    CONSTRAINT PK_Areas PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT UQ_Areas_Nombre UNIQUE NONCLUSTERED (Nombre),
    CONSTRAINT CK_Areas_Nombre_NoVacio CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
);
GO

CREATE TABLE dbo.Roles (
    Id          INT IDENTITY(1,1) NOT NULL,
    AreaId      INT               NOT NULL,
    Nombre      NVARCHAR(120)     NOT NULL,
    SueldoBase  DECIMAL(18,2)     NOT NULL,
    Activo      BIT               NOT NULL CONSTRAINT DF_Roles_Activo DEFAULT 1,

    CONSTRAINT PK_Roles PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT FK_Roles_Areas FOREIGN KEY (AreaId) REFERENCES dbo.Areas(Id) ON DELETE NO ACTION,
    CONSTRAINT UQ_Roles_Area_Nombre UNIQUE NONCLUSTERED (AreaId, Nombre),
    CONSTRAINT UQ_Roles_Id_Area UNIQUE NONCLUSTERED (Id, AreaId),
    CONSTRAINT CK_Roles_SueldoBase CHECK (SueldoBase > 0),
    CONSTRAINT CK_Roles_Nombre_NoVacio CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
);
GO

CREATE TABLE dbo.Empleados (
    Id           INT IDENTITY(1,1) NOT NULL,
    Legajo       NVARCHAR(30)      NOT NULL,
    Nombre       NVARCHAR(100)     NOT NULL,
    Apellido     NVARCHAR(100)     NOT NULL,
    Documento    NVARCHAR(30)      NOT NULL,
    Email        NVARCHAR(150)     NOT NULL CONSTRAINT DF_Empleados_Email DEFAULT N'',
    FechaIngreso DATE              NOT NULL CONSTRAINT DF_Empleados_FechaIngreso DEFAULT GETDATE(),
    AreaId       INT               NOT NULL,
    RolId        INT               NOT NULL,
    Activo       BIT               NOT NULL CONSTRAINT DF_Empleados_Activo DEFAULT 1,

    CONSTRAINT PK_Empleados PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT UQ_Empleados_Legajo UNIQUE NONCLUSTERED (Legajo),
    CONSTRAINT UQ_Empleados_Documento UNIQUE NONCLUSTERED (Documento),
    CONSTRAINT FK_Empleados_Areas FOREIGN KEY (AreaId) REFERENCES dbo.Areas(Id) ON DELETE NO ACTION,
    CONSTRAINT FK_Empleados_RolArea FOREIGN KEY (RolId, AreaId) REFERENCES dbo.Roles(Id, AreaId) ON DELETE NO ACTION,
    CONSTRAINT CK_Empleados_Legajo_NoVacio CHECK (LEN(LTRIM(RTRIM(Legajo))) > 0),
    CONSTRAINT CK_Empleados_Nombre_NoVacio CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0),
    CONSTRAINT CK_Empleados_Apellido_NoVacio CHECK (LEN(LTRIM(RTRIM(Apellido))) > 0),
    CONSTRAINT CK_Empleados_Doc_NoVacio CHECK (LEN(LTRIM(RTRIM(Documento))) > 0)
);
GO

CREATE TABLE dbo.ConceptosSalariales (
    Id           INT IDENTITY(1,1) NOT NULL,
    Codigo       NVARCHAR(30)      NOT NULL,
    Nombre       NVARCHAR(150)     NOT NULL,
    Tipo         TINYINT           NOT NULL,
    TipoCalculo  TINYINT           NOT NULL,
    Valor        DECIMAL(18,2)     NOT NULL,
    AplicaATodos BIT               NOT NULL CONSTRAINT DF_Conceptos_AplicaATodos DEFAULT 0,
    Activo       BIT               NOT NULL CONSTRAINT DF_Conceptos_Activo DEFAULT 1,

    CONSTRAINT PK_ConceptosSalariales PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT UQ_Conceptos_Codigo UNIQUE NONCLUSTERED (Codigo),
    CONSTRAINT CK_Conceptos_Tipo CHECK (Tipo IN (1, 2)),
    CONSTRAINT CK_Conceptos_TipoCalculo CHECK (TipoCalculo IN (1, 2)),
    CONSTRAINT CK_Conceptos_Valor CHECK (Valor > 0),
    CONSTRAINT CK_Conceptos_Codigo_NoVacio CHECK (LEN(LTRIM(RTRIM(Codigo))) > 0),
    CONSTRAINT CK_Conceptos_Nombre_NoVacio CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
);
GO

CREATE TABLE dbo.EmpleadoConceptos (
    Id                 INT IDENTITY(1,1) NOT NULL,
    EmpleadoId         INT               NOT NULL,
    ConceptoId         INT               NOT NULL,
    ValorPersonalizado DECIMAL(18,2)     NULL,
    Activo             BIT               NOT NULL CONSTRAINT DF_EmpleadoConceptos_Activo DEFAULT 1,

    CONSTRAINT PK_EmpleadoConceptos PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT FK_EmpleadoConceptos_Empleados FOREIGN KEY (EmpleadoId) REFERENCES dbo.Empleados(Id) ON DELETE CASCADE,
    CONSTRAINT FK_EmpleadoConceptos_Conceptos FOREIGN KEY (ConceptoId) REFERENCES dbo.ConceptosSalariales(Id) ON DELETE CASCADE,
    CONSTRAINT UQ_EmpleadoConceptos UNIQUE NONCLUSTERED (EmpleadoId, ConceptoId),
    CONSTRAINT CK_EmpleadoConceptos_Valor CHECK (ValorPersonalizado IS NULL OR ValorPersonalizado > 0)
);
GO

CREATE TABLE dbo.Feriados (
    Id          INT IDENTITY(1,1) NOT NULL,
    Fecha       DATE              NOT NULL,
    Descripcion NVARCHAR(150)     NOT NULL,
    Activo      BIT               NOT NULL CONSTRAINT DF_Feriados_Activo DEFAULT 1,

    CONSTRAINT PK_Feriados PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT UQ_Feriados_Fecha UNIQUE NONCLUSTERED (Fecha),
    CONSTRAINT CK_Feriados_Desc_NoVacio CHECK (LEN(LTRIM(RTRIM(Descripcion))) > 0)
);
GO

CREATE TABLE dbo.RegistrosAsistencia (
    Id               INT IDENTITY(1,1) NOT NULL,
    EmpleadoId       INT               NOT NULL,
    Fecha            DATE              NOT NULL,
    HoraEntrada      TIME(0)           NOT NULL,
    HoraSalida       TIME(0)           NOT NULL,
    Observacion      NVARCHAR(250)     NOT NULL CONSTRAINT DF_Asistencia_Obs DEFAULT N'',
    FechaImportacion DATETIME          NOT NULL CONSTRAINT DF_Asistencia_FechaImp DEFAULT GETDATE(),

    CONSTRAINT PK_RegistrosAsistencia PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT FK_Asistencia_Empleados FOREIGN KEY (EmpleadoId) REFERENCES dbo.Empleados(Id) ON DELETE NO ACTION,
    CONSTRAINT UQ_Asistencia_Empleado_Fecha UNIQUE NONCLUSTERED (EmpleadoId, Fecha),
    CONSTRAINT CK_Asistencia_Horario CHECK (HoraSalida >= HoraEntrada)
);
GO

CREATE TABLE dbo.Liquidaciones (
    Id                      INT IDENTITY(1,1) NOT NULL,
    EmpleadoId              INT               NOT NULL,
    Anio                    INT               NOT NULL,
    Mes                     INT               NOT NULL,
    FechaLiquidacion        DATETIME          NOT NULL CONSTRAINT DF_Liquidaciones_Fecha DEFAULT GETDATE(),
    AreaNombre              NVARCHAR(100)     NOT NULL,
    RolNombre               NVARCHAR(120)     NOT NULL,
    SueldoBase              DECIMAL(18,2)     NOT NULL,
    TotalAdicionales        DECIMAL(18,2)     NOT NULL,
    CantidadHorasExtras50   DECIMAL(10,2)     NOT NULL,
    MontoHorasExtras50      DECIMAL(18,2)     NOT NULL,
    CantidadHorasExtras100  DECIMAL(10,2)     NOT NULL,
    MontoHorasExtras100     DECIMAL(18,2)     NOT NULL,
    TotalHorasExtras        DECIMAL(18,2)     NOT NULL,
    TotalDeducciones        DECIMAL(18,2)     NOT NULL,
    CantidadDemoras         INT               NOT NULL,
    DescuentoDemoras        DECIMAL(18,2)     NOT NULL,
    SueldoNeto              DECIMAL(18,2)     NOT NULL,
    Anulada                 BIT               NOT NULL CONSTRAINT DF_Liquidaciones_Anulada DEFAULT 0,
    Observaciones           NVARCHAR(400)     NOT NULL CONSTRAINT DF_Liquidaciones_Obs DEFAULT N'',

    CONSTRAINT PK_Liquidaciones PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT FK_Liquidaciones_Empleados FOREIGN KEY (EmpleadoId) REFERENCES dbo.Empleados(Id) ON DELETE NO ACTION,
    CONSTRAINT CK_Liquidaciones_Anio CHECK (Anio BETWEEN 2000 AND 2100),
    CONSTRAINT CK_Liquidaciones_Mes CHECK (Mes BETWEEN 1 AND 12),
    CONSTRAINT CK_Liquidaciones_SueldoBase CHECK (SueldoBase >= 0)
);
GO

CREATE UNIQUE NONCLUSTERED INDEX UQ_Liquidaciones_Empleado_Periodo_Activa
    ON dbo.Liquidaciones (EmpleadoId, Anio, Mes)
    WHERE Anulada = 0;
GO

CREATE TABLE dbo.LiquidacionDetalles (
    Id             INT IDENTITY(1,1) NOT NULL,
    LiquidacionId  INT               NOT NULL,
    Categoria      NVARCHAR(40)      NOT NULL,
    Tipo           NVARCHAR(30)      NOT NULL,
    ConceptoId     INT               NULL,
    Descripcion    NVARCHAR(200)     NOT NULL,
    Cantidad       DECIMAL(10,2)     NOT NULL,
    ValorUnitario  DECIMAL(18,2)     NOT NULL,
    Importe        DECIMAL(18,2)     NOT NULL,

    CONSTRAINT PK_LiquidacionDetalles PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT FK_LiquidacionDetalles_Liquidaciones FOREIGN KEY (LiquidacionId) REFERENCES dbo.Liquidaciones(Id) ON DELETE CASCADE,
    CONSTRAINT FK_LiquidacionDetalles_Conceptos FOREIGN KEY (ConceptoId) REFERENCES dbo.ConceptosSalariales(Id) ON DELETE SET NULL
);
GO
