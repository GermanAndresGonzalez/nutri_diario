/* ==========================================================================
   NutriDiario - Base de datos
   Archivo  : 01_Esquema.sql
   Motor    : SQL Server 2016 o superior
   Proposito: crear la base NutriDiario si no existe, borrar las tablas
              existentes en orden inverso de dependencias (script
              re-ejecutable) y volver a crearlas con sus claves, indices y
              restricciones CHECK.
   Notas    : - No se crea tabla para EvaluacionAyuno: es un resultado
                calculado y no se persiste.
              - Las enumeraciones no tienen tabla: se guardan como INT con
                CHECK de valores validos.
              - Tipos: DATE para fechas de calendario, DATETIME2(0) para
                fecha y hora, TIME(0) para horas del dia.
   ========================================================================== */

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

/* --------------------------------------------------------------------------
   1. Base de datos
   -------------------------------------------------------------------------- */
IF DB_ID(N'NutriDiario') IS NULL
BEGIN
    CREATE DATABASE [NutriDiario] COLLATE Modern_Spanish_CI_AS;
END
GO

USE [NutriDiario];
GO

/* --------------------------------------------------------------------------
   2. Borrado de tablas en orden inverso de dependencias
      (hijas primero, raices al final)
   -------------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.ComentarioDia', N'U') IS NOT NULL DROP TABLE dbo.ComentarioDia;
IF OBJECT_ID(N'dbo.RegistroPeso', N'U') IS NOT NULL DROP TABLE dbo.RegistroPeso;
IF OBJECT_ID(N'dbo.Ejercicio', N'U') IS NOT NULL DROP TABLE dbo.Ejercicio;
IF OBJECT_ID(N'dbo.EvaluacionRegla', N'U') IS NOT NULL DROP TABLE dbo.EvaluacionRegla;
IF OBJECT_ID(N'dbo.EvaluacionComida', N'U') IS NOT NULL DROP TABLE dbo.EvaluacionComida;
IF OBJECT_ID(N'dbo.ItemIngerido', N'U') IS NOT NULL DROP TABLE dbo.ItemIngerido;
IF OBJECT_ID(N'dbo.RegistroComida', N'U') IS NOT NULL DROP TABLE dbo.RegistroComida;
IF OBJECT_ID(N'dbo.Restriccion', N'U') IS NOT NULL DROP TABLE dbo.Restriccion;
IF OBJECT_ID(N'dbo.Alimento', N'U') IS NOT NULL DROP TABLE dbo.Alimento;
IF OBJECT_ID(N'dbo.ReglaComposicion', N'U') IS NOT NULL DROP TABLE dbo.ReglaComposicion;
IF OBJECT_ID(N'dbo.HorarioComida', N'U') IS NOT NULL DROP TABLE dbo.HorarioComida;
IF OBJECT_ID(N'dbo.Protocolo', N'U') IS NOT NULL DROP TABLE dbo.Protocolo;
IF OBJECT_ID(N'dbo.Dieta', N'U') IS NOT NULL DROP TABLE dbo.Dieta;
GO

/* --------------------------------------------------------------------------
   3. Tablas
   -------------------------------------------------------------------------- */

/* 3.1 Dieta
   Tabla raiz: lleva UsuarioId. Una sola dieta activa por dispositivo
   (indice unico filtrado, ver seccion 4). */
CREATE TABLE dbo.Dieta
(
    Id              INT               IDENTITY (1, 1) NOT NULL,
    FechaCreacion   DATETIME2 (0)     NOT NULL CONSTRAINT DF_Dieta_FechaCreacion DEFAULT (SYSDATETIME()),
    UsuarioId       UNIQUEIDENTIFIER  NOT NULL,
    Nombre          NVARCHAR (100)    NOT NULL,
    Nutricionista   NVARCHAR (100)    NULL,
    FechaInicio     DATE              NOT NULL,
    FechaFin        DATE              NULL,
    Observaciones   NVARCHAR (1000)   NULL,
    Activa          BIT               NOT NULL,
    CONSTRAINT PK_Dieta PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT CK_Dieta_FechaFin CHECK (FechaFin IS NULL OR FechaFin >= FechaInicio)
);
GO

/* 3.2 Protocolo
   Si el tipo es 2 (AyunoIntermitente) la ventana es obligatoria. */
CREATE TABLE dbo.Protocolo
(
    Id             INT             IDENTITY (1, 1) NOT NULL,
    FechaCreacion  DATETIME2 (0)   NOT NULL CONSTRAINT DF_Protocolo_FechaCreacion DEFAULT (SYSDATETIME()),
    DietaId        INT             NOT NULL,
    Tipo           INT             NOT NULL,
    Nombre         NVARCHAR (100)  NOT NULL,
    VentanaInicio  TIME (0)        NULL,
    VentanaFin     TIME (0)        NULL,
    CONSTRAINT PK_Protocolo PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_Protocolo_Dieta FOREIGN KEY (DietaId) REFERENCES dbo.Dieta (Id) ON DELETE CASCADE,
    CONSTRAINT CK_Protocolo_Tipo CHECK (Tipo IN (1, 2, 3)),
    CONSTRAINT CK_Protocolo_VentanaAyuno CHECK (Tipo <> 2 OR (VentanaInicio IS NOT NULL AND VentanaFin IS NOT NULL))
);
GO

/* 3.3 HorarioComida */
CREATE TABLE dbo.HorarioComida
(
    Id                 INT            IDENTITY (1, 1) NOT NULL,
    FechaCreacion      DATETIME2 (0)  NOT NULL CONSTRAINT DF_HorarioComida_FechaCreacion DEFAULT (SYSDATETIME()),
    ProtocoloId        INT            NOT NULL,
    TipoComida         INT            NOT NULL,
    Hora               TIME (0)       NOT NULL,
    ToleranciaMinutos  INT            NOT NULL,
    CONSTRAINT PK_HorarioComida PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_HorarioComida_Protocolo FOREIGN KEY (ProtocoloId) REFERENCES dbo.Protocolo (Id) ON DELETE CASCADE,
    CONSTRAINT CK_HorarioComida_TipoComida CHECK (TipoComida IN (1, 2, 3, 4, 5))
);
GO

/* 3.4 ReglaComposicion
   TipoComida nulo significa que la regla aplica a todas las comidas. */
CREATE TABLE dbo.ReglaComposicion
(
    Id                     INT            IDENTITY (1, 1) NOT NULL,
    FechaCreacion          DATETIME2 (0)  NOT NULL CONSTRAINT DF_ReglaComposicion_FechaCreacion DEFAULT (SYSDATETIME()),
    DietaId                INT            NOT NULL,
    TipoComida             INT            NULL,
    Grupo                  INT            NOT NULL,
    PorcentajeObjetivo     DECIMAL (5, 2) NOT NULL,
    ToleranciaPorcentual   DECIMAL (5, 2) NOT NULL,
    Modo                   INT            NOT NULL,
    CONSTRAINT PK_ReglaComposicion PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_ReglaComposicion_Dieta FOREIGN KEY (DietaId) REFERENCES dbo.Dieta (Id) ON DELETE CASCADE,
    CONSTRAINT CK_ReglaComposicion_TipoComida CHECK (TipoComida IS NULL OR TipoComida IN (1, 2, 3, 4, 5)),
    CONSTRAINT CK_ReglaComposicion_Grupo CHECK (Grupo IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10)),
    CONSTRAINT CK_ReglaComposicion_Modo CHECK (Modo IN (1, 2)),
    CONSTRAINT CK_ReglaComposicion_PorcentajeObjetivo CHECK (PorcentajeObjetivo BETWEEN 0 AND 100),
    CONSTRAINT CK_ReglaComposicion_ToleranciaPorcentual CHECK (ToleranciaPorcentual BETWEEN 0 AND 100)
);
GO

/* 3.5 Alimento
   UsuarioId NULL = alimento precargado del sistema. */
CREATE TABLE dbo.Alimento
(
    Id             INT             IDENTITY (1, 1) NOT NULL,
    FechaCreacion  DATETIME2 (0)   NOT NULL CONSTRAINT DF_Alimento_FechaCreacion DEFAULT (SYSDATETIME()),
    UsuarioId      UNIQUEIDENTIFIER NULL,
    Nombre         NVARCHAR (100)  NOT NULL,
    Grupo          INT             NOT NULL,
    Clasificacion  INT             NOT NULL,
    CONSTRAINT PK_Alimento PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT CK_Alimento_Grupo CHECK (Grupo IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10)),
    CONSTRAINT CK_Alimento_Clasificacion CHECK (Clasificacion IN (0, 1, 2, 3))
);
GO

/* 3.6 Restriccion
   Los campos opcionales se completan segun el tipo de restriccion. */
CREATE TABLE dbo.Restriccion
(
    Id                INT             IDENTITY (1, 1) NOT NULL,
    FechaCreacion     DATETIME2 (0)   NOT NULL CONSTRAINT DF_Restriccion_FechaCreacion DEFAULT (SYSDATETIME()),
    DietaId           INT             NOT NULL,
    Tipo              INT             NOT NULL,
    Descripcion       NVARCHAR (250)  NOT NULL,
    AlimentoId        INT             NULL,
    Grupo             INT             NULL,
    Preparacion       INT             NULL,
    TipoComida        INT             NULL,
    HoraDesde         TIME (0)        NULL,
    HoraHasta         TIME (0)        NULL,
    MaximoPorSemana   INT             NULL,
    CONSTRAINT PK_Restriccion PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_Restriccion_Dieta FOREIGN KEY (DietaId) REFERENCES dbo.Dieta (Id) ON DELETE CASCADE,
    CONSTRAINT FK_Restriccion_Alimento FOREIGN KEY (AlimentoId) REFERENCES dbo.Alimento (Id),
    CONSTRAINT CK_Restriccion_Tipo CHECK (Tipo IN (1, 2, 3, 4, 5)),
    CONSTRAINT CK_Restriccion_Grupo CHECK (Grupo IS NULL OR Grupo IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10)),
    CONSTRAINT CK_Restriccion_Preparacion CHECK (Preparacion IS NULL OR Preparacion IN (1, 2, 3, 4, 5, 6)),
    CONSTRAINT CK_Restriccion_TipoComida CHECK (TipoComida IS NULL OR TipoComida IN (1, 2, 3, 4, 5))
);
GO

/* 3.7 RegistroComida
   Tabla raiz del diario: lleva UsuarioId. */
CREATE TABLE dbo.RegistroComida
(
    Id            INT             IDENTITY (1, 1) NOT NULL,
    FechaCreacion DATETIME2 (0)   NOT NULL CONSTRAINT DF_RegistroComida_FechaCreacion DEFAULT (SYSDATETIME()),
    UsuarioId     UNIQUEIDENTIFIER NOT NULL,
    DietaId       INT             NULL,
    TipoComida    INT             NOT NULL,
    Inicio        DATETIME2 (0)   NOT NULL,
    Fin           DATETIME2 (0)   NULL,
    Porciones     DECIMAL (4, 1)  NOT NULL,
    Comentarios   NVARCHAR (1000) NULL,
    CONSTRAINT PK_RegistroComida PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_RegistroComida_Dieta FOREIGN KEY (DietaId) REFERENCES dbo.Dieta (Id),
    CONSTRAINT CK_RegistroComida_TipoComida CHECK (TipoComida IN (1, 2, 3, 4, 5)),
    CONSTRAINT CK_RegistroComida_Porciones CHECK (Porciones > 0),
    CONSTRAINT CK_RegistroComida_Fin CHECK (Fin IS NULL OR Fin >= Inicio)
);
GO

/* 3.8 ItemIngerido */
CREATE TABLE dbo.ItemIngerido
(
    Id                INT            IDENTITY (1, 1) NOT NULL,
    FechaCreacion     DATETIME2 (0)  NOT NULL CONSTRAINT DF_ItemIngerido_FechaCreacion DEFAULT (SYSDATETIME()),
    RegistroComidaId  INT            NOT NULL,
    Nombre            NVARCHAR (100) NOT NULL,
    AlimentoId        INT            NULL,
    Grupo             INT            NOT NULL,
    Preparacion       INT            NOT NULL,
    Cantidad          DECIMAL (8, 2) NOT NULL,
    Unidad            INT            NOT NULL,
    CONSTRAINT PK_ItemIngerido PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_ItemIngerido_RegistroComida FOREIGN KEY (RegistroComidaId) REFERENCES dbo.RegistroComida (Id) ON DELETE CASCADE,
    CONSTRAINT FK_ItemIngerido_Alimento FOREIGN KEY (AlimentoId) REFERENCES dbo.Alimento (Id),
    CONSTRAINT CK_ItemIngerido_Grupo CHECK (Grupo IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10)),
    CONSTRAINT CK_ItemIngerido_Preparacion CHECK (Preparacion IN (1, 2, 3, 4, 5, 6)),
    CONSTRAINT CK_ItemIngerido_Unidad CHECK (Unidad IN (1, 2))
);
GO

/* 3.9 EvaluacionComida
   Una sola evaluacion por registro de comida (indice unico). */
CREATE TABLE dbo.EvaluacionComida
(
    Id                  INT           IDENTITY (1, 1) NOT NULL,
    FechaCreacion       DATETIME2 (0) NOT NULL CONSTRAINT DF_EvaluacionComida_FechaCreacion DEFAULT (SYSDATETIME()),
    RegistroComidaId    INT           NOT NULL,
    ResultadoGeneral    INT           NOT NULL,
    FechaEvaluacion     DATETIME2 (0) NOT NULL,
    CONSTRAINT PK_EvaluacionComida PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_EvaluacionComida_RegistroComida FOREIGN KEY (RegistroComidaId) REFERENCES dbo.RegistroComida (Id) ON DELETE CASCADE,
    CONSTRAINT UQ_EvaluacionComida_RegistroComidaId UNIQUE (RegistroComidaId),
    CONSTRAINT CK_EvaluacionComida_ResultadoGeneral CHECK (ResultadoGeneral IN (0, 1, 2))
);
GO

/* 3.10 EvaluacionRegla
   Como maximo uno de los tres origenes puede tener valor. */
CREATE TABLE dbo.EvaluacionRegla
(
    Id                  INT            IDENTITY (1, 1) NOT NULL,
    FechaCreacion       DATETIME2 (0)  NOT NULL CONSTRAINT DF_EvaluacionRegla_FechaCreacion DEFAULT (SYSDATETIME()),
    EvaluacionComidaId  INT            NOT NULL,
    Descripcion         NVARCHAR (250) NOT NULL,
    Resultado           INT            NOT NULL,
    ValorEsperado       NVARCHAR (100) NULL,
    ValorObtenido       NVARCHAR (100) NULL,
    Mensaje             NVARCHAR (250) NULL,
    ReglaComposicionId  INT            NULL,
    RestriccionId       INT            NULL,
    ProtocoloId         INT            NULL,
    CONSTRAINT PK_EvaluacionRegla PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_EvaluacionRegla_EvaluacionComida FOREIGN KEY (EvaluacionComidaId) REFERENCES dbo.EvaluacionComida (Id) ON DELETE CASCADE,
    CONSTRAINT FK_EvaluacionRegla_ReglaComposicion FOREIGN KEY (ReglaComposicionId) REFERENCES dbo.ReglaComposicion (Id),
    CONSTRAINT FK_EvaluacionRegla_Restriccion FOREIGN KEY (RestriccionId) REFERENCES dbo.Restriccion (Id),
    CONSTRAINT FK_EvaluacionRegla_Protocolo FOREIGN KEY (ProtocoloId) REFERENCES dbo.Protocolo (Id),
    CONSTRAINT CK_EvaluacionRegla_Resultado CHECK (Resultado IN (0, 1, 2)),
    CONSTRAINT CK_EvaluacionRegla_UnOrigen CHECK
    (
        (CASE WHEN ReglaComposicionId IS NOT NULL THEN 1 ELSE 0 END
         + CASE WHEN RestriccionId IS NOT NULL THEN 1 ELSE 0 END
         + CASE WHEN ProtocoloId IS NOT NULL THEN 1 ELSE 0 END) <= 1
    )
);
GO

/* 3.11 Ejercicio
   Tabla raiz: lleva UsuarioId. */
CREATE TABLE dbo.Ejercicio
(
    Id               INT             IDENTITY (1, 1) NOT NULL,
    FechaCreacion    DATETIME2 (0)   NOT NULL CONSTRAINT DF_Ejercicio_FechaCreacion DEFAULT (SYSDATETIME()),
    UsuarioId        UNIQUEIDENTIFIER NOT NULL,
    Fecha            DATE            NOT NULL,
    Tipo             INT             NOT NULL,
    DuracionMinutos  INT             NOT NULL,
    Intensidad       INT             NOT NULL,
    Comentarios      NVARCHAR (1000) NULL,
    CONSTRAINT PK_Ejercicio PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT CK_Ejercicio_Tipo CHECK (Tipo IN (1, 2, 3, 4, 5)),
    CONSTRAINT CK_Ejercicio_Intensidad CHECK (Intensidad IN (1, 2, 3)),
    CONSTRAINT CK_Ejercicio_DuracionMinutos CHECK (DuracionMinutos > 0)
);
GO

/* 3.12 RegistroPeso
   Tabla raiz: lleva UsuarioId. */
CREATE TABLE dbo.RegistroPeso
(
    Id            INT            IDENTITY (1, 1) NOT NULL,
    FechaCreacion DATETIME2 (0)  NOT NULL CONSTRAINT DF_RegistroPeso_FechaCreacion DEFAULT (SYSDATETIME()),
    UsuarioId     UNIQUEIDENTIFIER NOT NULL,
    Fecha         DATE           NOT NULL,
    PesoKg        DECIMAL (5, 2) NOT NULL,
    Nota          NVARCHAR (1000) NULL,
    CONSTRAINT PK_RegistroPeso PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT CK_RegistroPeso_PesoKg CHECK (PesoKg > 0)
);
GO

/* 3.13 ComentarioDia
   Tabla raiz: lleva UsuarioId. Un comentario por dia y dispositivo
   (indice unico). */
CREATE TABLE dbo.ComentarioDia
(
    Id            INT             IDENTITY (1, 1) NOT NULL,
    FechaCreacion DATETIME2 (0)   NOT NULL CONSTRAINT DF_ComentarioDia_FechaCreacion DEFAULT (SYSDATETIME()),
    UsuarioId     UNIQUEIDENTIFIER NOT NULL,
    Fecha         DATE            NOT NULL,
    Texto         NVARCHAR (1000) NOT NULL,
    CONSTRAINT PK_ComentarioDia PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_ComentarioDia_UsuarioId_Fecha UNIQUE (UsuarioId, Fecha)
);
GO

/* --------------------------------------------------------------------------
   4. Indices
   -------------------------------------------------------------------------- */

/* 4.1 Dieta: busqueda por dispositivo y una sola dieta activa por dispositivo. */
CREATE INDEX IX_Dieta_UsuarioId ON dbo.Dieta (UsuarioId);
GO

CREATE INDEX IX_Dieta_UsuarioId_FechaInicio ON dbo.Dieta (UsuarioId, FechaInicio);
GO

CREATE UNIQUE INDEX UQ_Dieta_UsuarioActiva ON dbo.Dieta (UsuarioId) WHERE Activa = 1;
GO

/* 4.2 Claves foraneas de la dieta. */
CREATE INDEX IX_Protocolo_DietaId ON dbo.Protocolo (DietaId);
GO

CREATE INDEX IX_HorarioComida_ProtocoloId ON dbo.HorarioComida (ProtocoloId);
GO

CREATE INDEX IX_ReglaComposicion_DietaId ON dbo.ReglaComposicion (DietaId);
GO

CREATE INDEX IX_Restriccion_DietaId ON dbo.Restriccion (DietaId);
GO

CREATE INDEX IX_Restriccion_AlimentoId ON dbo.Restriccion (AlimentoId);
GO

/* 4.3 Alimento: sugerencia de grupo por nombre y listado por dispositivo. */
CREATE INDEX IX_Alimento_Nombre ON dbo.Alimento (Nombre);
GO

CREATE INDEX IX_Alimento_UsuarioId ON dbo.Alimento (UsuarioId);
GO

/* 4.4 Diario: registros por dispositivo y por dia. */
CREATE INDEX IX_RegistroComida_UsuarioId ON dbo.RegistroComida (UsuarioId);
GO

CREATE INDEX IX_RegistroComida_UsuarioId_Inicio ON dbo.RegistroComida (UsuarioId, Inicio);
GO

CREATE INDEX IX_RegistroComida_DietaId ON dbo.RegistroComida (DietaId);
GO

CREATE INDEX IX_ItemIngerido_RegistroComidaId ON dbo.ItemIngerido (RegistroComidaId);
GO

CREATE INDEX IX_ItemIngerido_AlimentoId ON dbo.ItemIngerido (AlimentoId);
GO

CREATE INDEX IX_EvaluacionRegla_EvaluacionComidaId ON dbo.EvaluacionRegla (EvaluacionComidaId);
GO

CREATE INDEX IX_EvaluacionRegla_ReglaComposicionId ON dbo.EvaluacionRegla (ReglaComposicionId);
GO

CREATE INDEX IX_EvaluacionRegla_RestriccionId ON dbo.EvaluacionRegla (RestriccionId);
GO

CREATE INDEX IX_EvaluacionRegla_ProtocoloId ON dbo.EvaluacionRegla (ProtocoloId);
GO

/* 4.5 Seguimiento: por dispositivo y por fecha. */
CREATE INDEX IX_Ejercicio_UsuarioId ON dbo.Ejercicio (UsuarioId);
GO

CREATE INDEX IX_Ejercicio_UsuarioId_Fecha ON dbo.Ejercicio (UsuarioId, Fecha);
GO

CREATE INDEX IX_RegistroPeso_UsuarioId ON dbo.RegistroPeso (UsuarioId);
GO

CREATE INDEX IX_RegistroPeso_UsuarioId_Fecha ON dbo.RegistroPeso (UsuarioId, Fecha);
GO

PRINT 'Esquema de NutriDiario creado correctamente.';
GO
