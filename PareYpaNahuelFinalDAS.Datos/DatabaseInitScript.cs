namespace PareYpaNahuelFinalDAS.Datos
{
    public static class DatabaseInitScript
    {
        public const string ScriptCrearBaseDatos = @"
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'LiquidacionSueldosDB')
BEGIN
    CREATE DATABASE LiquidacionSueldosDB;
END";

        public const string ScriptCrearTablasEIndices = @"
IF OBJECT_ID(N'dbo.LiquidacionDetalles', N'U') IS NOT NULL DROP TABLE dbo.LiquidacionDetalles;
IF OBJECT_ID(N'dbo.Liquidaciones', N'U') IS NOT NULL DROP TABLE dbo.Liquidaciones;
IF OBJECT_ID(N'dbo.RegistrosAsistencia', N'U') IS NOT NULL DROP TABLE dbo.RegistrosAsistencia;
IF OBJECT_ID(N'dbo.EmpleadoConceptos', N'U') IS NOT NULL DROP TABLE dbo.EmpleadoConceptos;
IF OBJECT_ID(N'dbo.ConceptosSalariales', N'U') IS NOT NULL DROP TABLE dbo.ConceptosSalariales;
IF OBJECT_ID(N'dbo.Feriados', N'U') IS NOT NULL DROP TABLE dbo.Feriados;
IF OBJECT_ID(N'dbo.Empleados', N'U') IS NOT NULL DROP TABLE dbo.Empleados;
IF OBJECT_ID(N'dbo.Roles', N'U') IS NOT NULL DROP TABLE dbo.Roles;
IF OBJECT_ID(N'dbo.Areas', N'U') IS NOT NULL DROP TABLE dbo.Areas;

CREATE TABLE dbo.Areas (
    Id          INT IDENTITY(1,1) NOT NULL,
    Nombre      NVARCHAR(100)     NOT NULL,
    Descripcion NVARCHAR(250)     NOT NULL CONSTRAINT DF_Areas_Descripcion DEFAULT N'',
    Activo      BIT               NOT NULL CONSTRAINT DF_Areas_Activo DEFAULT 1,

    CONSTRAINT PK_Areas PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT UQ_Areas_Nombre UNIQUE NONCLUSTERED (Nombre),
    CONSTRAINT CK_Areas_Nombre_NoVacio CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
);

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

CREATE TABLE dbo.Feriados (
    Id          INT IDENTITY(1,1) NOT NULL,
    Fecha       DATE              NOT NULL,
    Descripcion NVARCHAR(150)     NOT NULL,
    Activo      BIT               NOT NULL CONSTRAINT DF_Feriados_Activo DEFAULT 1,

    CONSTRAINT PK_Feriados PRIMARY KEY CLUSTERED (Id ASC),
    CONSTRAINT UQ_Feriados_Fecha UNIQUE NONCLUSTERED (Fecha),
    CONSTRAINT CK_Feriados_Desc_NoVacio CHECK (LEN(LTRIM(RTRIM(Descripcion))) > 0)
);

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

CREATE UNIQUE NONCLUSTERED INDEX UQ_Liquidaciones_Empleado_Periodo_Activa
    ON dbo.Liquidaciones (EmpleadoId, Anio, Mes)
    WHERE Anulada = 0;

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

CREATE NONCLUSTERED INDEX IX_Roles_AreaId ON dbo.Roles(AreaId);
CREATE NONCLUSTERED INDEX IX_Empleados_AreaRol ON dbo.Empleados(AreaId, RolId);
CREATE NONCLUSTERED INDEX IX_Asistencia_Fecha ON dbo.RegistrosAsistencia(Fecha);
CREATE NONCLUSTERED INDEX IX_Liquidaciones_Periodo ON dbo.Liquidaciones(Anio, Mes);
CREATE NONCLUSTERED INDEX IX_LiquidacionDetalles_LiquidacionId ON dbo.LiquidacionDetalles(LiquidacionId);";

        public const string ScriptDatosIniciales = @"
-- 1. Áreas de Infusiones del Litoral S.A.
INSERT INTO dbo.Areas (Nombre, Descripcion, Activo) VALUES
(N'Producción', N'Elaboración, molienda, mezcla y envasado de saquitos de té, café y yerba mate', 1),
(N'Administración', N'Gestión administrativa, contable y recursos humanos', 1),
(N'Logística', N'Almacenamiento, stock y distribución de mercadería', 1),
(N'Mantenimiento', N'Mantenimiento preventivo y correctivo de maquinaria de planta', 1),
(N'Control de calidad', N'Inspección de materias primas y producto terminado', 1);

-- 2. Roles por Área (cada rol pertenece a una única área y define su sueldo base mensual)
DECLARE @IdProd INT = (SELECT Id FROM dbo.Areas WHERE Nombre = N'Producción');
DECLARE @IdAdm  INT = (SELECT Id FROM dbo.Areas WHERE Nombre = N'Administración');
DECLARE @IdLog  INT = (SELECT Id FROM dbo.Areas WHERE Nombre = N'Logística');
DECLARE @IdMant INT = (SELECT Id FROM dbo.Areas WHERE Nombre = N'Mantenimiento');
DECLARE @IdCal  INT = (SELECT Id FROM dbo.Areas WHERE Nombre = N'Control de calidad');

INSERT INTO dbo.Roles (AreaId, Nombre, SueldoBase, Activo) VALUES
(@IdProd, N'Operario', 900000.00, 1),
(@IdProd, N'Supervisor', 1350000.00, 1),
(@IdProd, N'Encargado', 1650000.00, 1),
(@IdAdm,  N'Auxiliar Administrativo', 850000.00, 1),
(@IdAdm,  N'Analista Contable', 1200000.00, 1),
(@IdLog,  N'Operario de Depósito', 880000.00, 1),
(@IdLog,  N'Coordinador Logístico', 1300000.00, 1),
(@IdMant, N'Técnico de Mantenimiento', 1100000.00, 1),
(@IdMant, N'Jefe de Mantenimiento', 1550000.00, 1),
(@IdCal,  N'Inspector de Calidad', 1050000.00, 1),
(@IdCal,  N'Responsable de Calidad', 1450000.00, 1);

-- 3. Empleados iniciales
DECLARE @RolOpProd  INT = (SELECT Id FROM dbo.Roles WHERE AreaId = @IdProd AND Nombre = N'Operario');
DECLARE @RolSupProd INT = (SELECT Id FROM dbo.Roles WHERE AreaId = @IdProd AND Nombre = N'Supervisor');
DECLARE @RolAuxAdm  INT = (SELECT Id FROM dbo.Roles WHERE AreaId = @IdAdm  AND Nombre = N'Auxiliar Administrativo');
DECLARE @RolOpLog   INT = (SELECT Id FROM dbo.Roles WHERE AreaId = @IdLog  AND Nombre = N'Operario de Depósito');
DECLARE @RolTecMant INT = (SELECT Id FROM dbo.Roles WHERE AreaId = @IdMant AND Nombre = N'Técnico de Mantenimiento');
DECLARE @RolInsCal  INT = (SELECT Id FROM dbo.Roles WHERE AreaId = @IdCal  AND Nombre = N'Inspector de Calidad');

INSERT INTO dbo.Empleados (Legajo, Nombre, Apellido, Documento, Email, FechaIngreso, AreaId, RolId, Activo) VALUES
(N'1001', N'Carlos', N'Gómez', N'32456789', N'cgomez@infusioneslitoral.com', '2022-03-15', @IdProd, @RolOpProd, 1),
(N'1002', N'María', N'Fernández', N'34112233', N'mfernandez@infusioneslitoral.com', '2021-07-01', @IdProd, @RolSupProd, 1),
(N'1003', N'Lucía', N'Pérez', N'36998877', N'lperez@infusioneslitoral.com', '2023-02-10', @IdAdm, @RolAuxAdm, 1),
(N'1004', N'Juan', N'Martínez', N'31554433', N'jmartinez@infusioneslitoral.com', '2022-11-20', @IdLog, @RolOpLog, 1),
(N'1005', N'Roberto', N'Sánchez', N'29887766', N'rsanchez@infusioneslitoral.com', '2020-05-12', @IdMant, @RolTecMant, 1),
(N'1006', N'Valeria', N'Rodríguez', N'35667788', N'vrodriguez@infusioneslitoral.com', '2023-09-04', @IdCal, @RolInsCal, 1);

-- 4. Conceptos Salariales (Adicionales = 1, Deducciones = 2; MontoFijo = 1, Porcentaje = 2)
INSERT INTO dbo.ConceptosSalariales (Codigo, Nombre, Tipo, TipoCalculo, Valor, AplicaATodos, Activo) VALUES
(N'ADI-PRES', N'Presentismo', 1, 1, 45000.00, 0, 1),
(N'ADI-ANT',  N'Adicional por Antigüedad', 1, 2, 5.00, 0, 1),
(N'ADI-TIT',  N'Adicional por Título', 1, 2, 10.00, 0, 1),
(N'ADI-PROD', N'Premio Producción', 1, 1, 60000.00, 0, 1),
(N'DED-JUB',  N'Jubilación (11%)', 2, 2, 11.00, 1, 1),
(N'DED-OS',   N'Obra Social (3%)', 2, 2, 3.00, 1, 1),
(N'DED-LEY',  N'Ley 19.032 / PAMI (3%)', 2, 2, 3.00, 1, 1),
(N'DED-SIND', N'Cuota Sindical (2%)', 2, 2, 2.00, 0, 1),
(N'DED-ANT',  N'Anticipo de Sueldo', 2, 1, 30000.00, 0, 1);

-- 5. Asignación de conceptos específicos a empleados
DECLARE @Emp1 INT = (SELECT Id FROM dbo.Empleados WHERE Legajo = N'1001');
DECLARE @Emp2 INT = (SELECT Id FROM dbo.Empleados WHERE Legajo = N'1002');
DECLARE @Emp3 INT = (SELECT Id FROM dbo.Empleados WHERE Legajo = N'1003');
DECLARE @Emp5 INT = (SELECT Id FROM dbo.Empleados WHERE Legajo = N'1005');

DECLARE @ConPres INT = (SELECT Id FROM dbo.ConceptosSalariales WHERE Codigo = N'ADI-PRES');
DECLARE @ConProd INT = (SELECT Id FROM dbo.ConceptosSalariales WHERE Codigo = N'ADI-PROD');
DECLARE @ConAnt  INT = (SELECT Id FROM dbo.ConceptosSalariales WHERE Codigo = N'ADI-ANT');
DECLARE @ConTit  INT = (SELECT Id FROM dbo.ConceptosSalariales WHERE Codigo = N'ADI-TIT');
DECLARE @ConSind INT = (SELECT Id FROM dbo.ConceptosSalariales WHERE Codigo = N'DED-SIND');

INSERT INTO dbo.EmpleadoConceptos (EmpleadoId, ConceptoId, Activo) VALUES
(@Emp1, @ConProd, 1),
(@Emp1, @ConSind, 1),
(@Emp2, @ConPres, 1),
(@Emp2, @ConAnt,  1),
(@Emp3, @ConTit,  1),
(@Emp5, @ConAnt,  1),
(@Emp5, @ConSind, 1);

-- 6. Feriados nacionales de referencia
INSERT INTO dbo.Feriados (Fecha, Descripcion, Activo) VALUES
('2026-01-01', N'Año Nuevo', 1),
('2026-03-24', N'Día Nacional de la Memoria por la Verdad y la Justicia', 1),
('2026-04-02', N'Día del Veterano y de los Caídos en la Guerra de Malvinas', 1),
('2026-05-01', N'Día del Trabajador', 1),
('2026-05-25', N'Día de la Revolución de Mayo', 1),
('2026-06-20', N'Paso a la Inmortalidad del Gral. Manuel Belgrano', 1),
('2026-07-09', N'Día de la Independencia', 1),
('2026-12-08', N'Inmaculada Concepción de María', 1),
('2026-12-25', N'Navidad', 1);";
    }
}
