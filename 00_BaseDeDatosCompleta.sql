/* =========================================================================
   SISTEMA WEB DE GESTION DE SOPORTE TECNICO EMPRESARIAL
   Tech Solutions TI
   SCRIPT MAESTRO - Crea la base de datos completa con las 25 entidades
   Ejecutar este archivo UNA SOLA VEZ en una base de datos nueva.
   ========================================================================= */

-- 1. Crear la base de datos
CREATE DATABASE TechSolutionsTI;
GO

USE TechSolutionsTI;
GO

/* =========================================================================
   NUCLEO ORIGINAL (8 entidades)
   ========================================================================= */

/* ================== Cliente ================== */
CREATE TABLE Cliente (
    ClienteId           INT IDENTITY(1,1) PRIMARY KEY,
    Rnc                 VARCHAR(20)  NOT NULL UNIQUE,
    NombreCliente       VARCHAR(150) NOT NULL,
    TipoCliente         VARCHAR(50)  NOT NULL,
    DireccionPrincipal  VARCHAR(200) NOT NULL,
    Telefono            VARCHAR(20)  NOT NULL,
    CorreoCorporativo   VARCHAR(150) NOT NULL,
    FechaRegistro       DATETIME     NOT NULL DEFAULT GETDATE(),
    Estado              VARCHAR(20)  NOT NULL DEFAULT 'Activo'
);
GO

/* ================== Usuario (incluye Rol desde el inicio) ================== */
CREATE TABLE Usuario (
    UsuarioId        INT IDENTITY(1,1) PRIMARY KEY,
    NombreUsuario    VARCHAR(50)  NOT NULL UNIQUE,
    ClaveHash        VARCHAR(255) NOT NULL,
    Correo           VARCHAR(150) NOT NULL UNIQUE,
    FechaCreacion    DATETIME     NOT NULL DEFAULT GETDATE(),
    UltimoAcceso     DATETIME     NULL,
    IntentosFallidos INT          NOT NULL DEFAULT 0,
    Estado           VARCHAR(20)  NOT NULL DEFAULT 'Activo',
    FotoPerfil       VARCHAR(255) NULL,
    Rol              VARCHAR(20)  NOT NULL DEFAULT 'Agente'
);
GO

/* ================== SucursalCliente ================== */
CREATE TABLE SucursalCliente (
    SucursalId       INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId        INT NOT NULL,
    CodigoSucursal   VARCHAR(20)  NOT NULL UNIQUE,
    NombreSucursal   VARCHAR(150) NOT NULL,
    Provincia        VARCHAR(100) NOT NULL,
    Municipio        VARCHAR(100) NOT NULL,
    Direccion        VARCHAR(200) NOT NULL,
    Telefono         VARCHAR(20)  NOT NULL,
    Estado           VARCHAR(20)  NOT NULL DEFAULT 'Activo',
    CONSTRAINT FK_SucursalCliente_Cliente FOREIGN KEY (ClienteId)
        REFERENCES Cliente(ClienteId)
);
GO

/* ================== Tecnico ================== */
CREATE TABLE Tecnico (
    TecnicoId       INT IDENTITY(1,1) PRIMARY KEY,
    CodigoTecnico   VARCHAR(20)  NOT NULL UNIQUE,
    Nombres         VARCHAR(100) NOT NULL,
    Apellidos       VARCHAR(100) NOT NULL,
    Cedula          VARCHAR(20)  NOT NULL UNIQUE,
    Telefono        VARCHAR(20)  NOT NULL,
    Correo          VARCHAR(150) NOT NULL,
    Especialidad    VARCHAR(100) NOT NULL,
    Estado          VARCHAR(20)  NOT NULL DEFAULT 'Activo'
);
GO

/* ================== CategoriaServicio ================== */
CREATE TABLE CategoriaServicio (
    CategoriaId          INT IDENTITY(1,1) PRIMARY KEY,
    NombreCategoria      VARCHAR(100) NOT NULL,
    Descripcion          VARCHAR(255) NULL,
    PrioridadDefault     VARCHAR(20)  NOT NULL,
    TiempoRespuestaHoras INT          NOT NULL,
    Estado               VARCHAR(20)  NOT NULL DEFAULT 'Activo',
    FechaCreacion        DATETIME     NOT NULL DEFAULT GETDATE(),
    UsuarioRegistro      INT NOT NULL,
    CONSTRAINT FK_CategoriaServicio_Usuario FOREIGN KEY (UsuarioRegistro)
        REFERENCES Usuario(UsuarioId)
);
GO

/* ================== ActivoTecnologico ================== */
CREATE TABLE ActivoTecnologico (
    ActivoId       INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId      INT NOT NULL,
    SucursalId     INT NOT NULL,
    CodigoActivo   VARCHAR(20)  NOT NULL UNIQUE,
    TipoActivo     VARCHAR(50)  NOT NULL,
    Marca          VARCHAR(50)  NOT NULL,
    Modelo         VARCHAR(50)  NOT NULL,
    NumeroSerie    VARCHAR(50)  NOT NULL UNIQUE,
    Estado         VARCHAR(20)  NOT NULL DEFAULT 'Activo',
    CONSTRAINT FK_ActivoTecnologico_Cliente FOREIGN KEY (ClienteId)
        REFERENCES Cliente(ClienteId),
    CONSTRAINT FK_ActivoTecnologico_Sucursal FOREIGN KEY (SucursalId)
        REFERENCES SucursalCliente(SucursalId)
);
GO

/* ================== Ticket ================== */
CREATE TABLE Ticket (
    TicketId       INT IDENTITY(1,1) PRIMARY KEY,
    NumeroTicket   VARCHAR(20)  NOT NULL UNIQUE,
    ClienteId      INT NOT NULL,
    SucursalId     INT NOT NULL,
    CategoriaId    INT NOT NULL,
    FechaCreacion  DATETIME NOT NULL DEFAULT GETDATE(),
    Prioridad      VARCHAR(20) NOT NULL,
    Estado         VARCHAR(20) NOT NULL DEFAULT 'Abierto',
    Descripcion    VARCHAR(MAX) NOT NULL,
    CONSTRAINT FK_Ticket_Cliente FOREIGN KEY (ClienteId)
        REFERENCES Cliente(ClienteId),
    CONSTRAINT FK_Ticket_Sucursal FOREIGN KEY (SucursalId)
        REFERENCES SucursalCliente(SucursalId),
    CONSTRAINT FK_Ticket_Categoria FOREIGN KEY (CategoriaId)
        REFERENCES CategoriaServicio(CategoriaId)
);
GO

/* ================== AsignacionTicket ================== */
CREATE TABLE AsignacionTicket (
    AsignacionId     INT IDENTITY(1,1) PRIMARY KEY,
    TicketId         INT NOT NULL,
    TecnicoId        INT NOT NULL,
    FechaAsignacion  DATETIME NOT NULL DEFAULT GETDATE(),
    FechaAceptacion  DATETIME NULL,
    FechaCierre      DATETIME NULL,
    Estado           VARCHAR(20) NOT NULL DEFAULT 'Pendiente',
    Observaciones    VARCHAR(255) NULL,
    CONSTRAINT FK_AsignacionTicket_Ticket FOREIGN KEY (TicketId)
        REFERENCES Ticket(TicketId),
    CONSTRAINT FK_AsignacionTicket_Tecnico FOREIGN KEY (TecnicoId)
        REFERENCES Tecnico(TecnicoId)
);
GO

/* ================== ProblemaAdicionalTicket (incluye cotejo desde el inicio) ================== */
CREATE TABLE ProblemaAdicionalTicket (
    ProblemaId      INT IDENTITY(1,1) PRIMARY KEY,
    TicketId        INT NOT NULL,
    Descripcion     VARCHAR(255) NOT NULL,
    FechaAgregado   DATETIME NOT NULL DEFAULT GETDATE(),
    Resuelto        BIT NOT NULL DEFAULT 0,
    FechaResuelto   DATETIME NULL,
    CONSTRAINT FK_ProblemaAdicional_Ticket FOREIGN KEY (TicketId)
        REFERENCES Ticket(TicketId)
        ON DELETE CASCADE
);
GO

/* =========================================================================
   GRUPO 1 - Identidad, contactos y roles detallados
   ========================================================================= */

CREATE TABLE EmpresaSoporte (
    EmpresaId       INT IDENTITY(1,1) PRIMARY KEY,
    NombreEmpresa   VARCHAR(150) NOT NULL,
    Rnc             VARCHAR(20)  NOT NULL,
    Direccion       VARCHAR(200) NOT NULL,
    Telefono        VARCHAR(20)  NOT NULL,
    Correo          VARCHAR(150) NOT NULL,
    SitioWeb        VARCHAR(150) NULL,
    Logo            VARCHAR(255) NULL,
    FechaRegistro   DATETIME NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE ContactoCliente (
    ContactoId   INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId    INT NOT NULL,
    Nombres      VARCHAR(100) NOT NULL,
    Apellidos    VARCHAR(100) NOT NULL,
    Cargo        VARCHAR(100) NOT NULL,
    Telefono     VARCHAR(20)  NOT NULL,
    Correo       VARCHAR(150) NOT NULL,
    EsPrincipal  BIT NOT NULL DEFAULT 0,
    Estado       VARCHAR(20)  NOT NULL DEFAULT 'Activo',
    CONSTRAINT FK_ContactoCliente_Cliente FOREIGN KEY (ClienteId)
        REFERENCES Cliente(ClienteId) ON DELETE CASCADE
);
GO

CREATE TABLE Rol (
    RolId           INT IDENTITY(1,1) PRIMARY KEY,
    NombreRol       VARCHAR(50)  NOT NULL UNIQUE,
    Descripcion     VARCHAR(255) NULL,
    NivelAcceso     INT NOT NULL DEFAULT 1,
    PuedeCrear      BIT NOT NULL DEFAULT 0,
    PuedeModificar  BIT NOT NULL DEFAULT 0,
    PuedeEliminar   BIT NOT NULL DEFAULT 0,
    PuedeConsultar  BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Permiso (
    PermisoId       INT IDENTITY(1,1) PRIMARY KEY,
    NombrePermiso   VARCHAR(100) NOT NULL,
    Modulo          VARCHAR(100) NOT NULL,
    Accion          VARCHAR(50)  NOT NULL,
    Descripcion     VARCHAR(255) NULL,
    FechaCreacion   DATETIME NOT NULL DEFAULT GETDATE(),
    Estado          BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE UsuarioRol (
    UsuarioRolId     INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId        INT NOT NULL,
    RolId            INT NOT NULL,
    FechaAsignacion  DATETIME NOT NULL DEFAULT GETDATE(),
    AsignadoPor      INT NULL,
    Estado           BIT NOT NULL DEFAULT 1,
    Observacion      VARCHAR(255) NULL,
    CONSTRAINT FK_UsuarioRol_Usuario FOREIGN KEY (UsuarioId)
        REFERENCES Usuario(UsuarioId) ON DELETE CASCADE,
    CONSTRAINT FK_UsuarioRol_Rol FOREIGN KEY (RolId)
        REFERENCES Rol(RolId) ON DELETE NO ACTION,
    CONSTRAINT FK_UsuarioRol_AsignadoPor FOREIGN KEY (AsignadoPor)
        REFERENCES Usuario(UsuarioId) ON DELETE NO ACTION
);
GO

/* =========================================================================
   GRUPO 2 - Contratos y seguimiento de tickets
   ========================================================================= */

CREATE TABLE ContratoServicio (
    ContratoId      INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId       INT NOT NULL,
    NumeroContrato  VARCHAR(30) NOT NULL UNIQUE,
    FechaInicio     DATE NOT NULL,
    FechaFin        DATE NOT NULL,
    MontoMensual    DECIMAL(12,2) NOT NULL,
    TipoContrato    VARCHAR(50) NOT NULL,
    Estado          VARCHAR(20) NOT NULL DEFAULT 'Activo',
    Observaciones   VARCHAR(255) NULL,
    CONSTRAINT FK_ContratoServicio_Cliente FOREIGN KEY (ClienteId)
        REFERENCES Cliente(ClienteId) ON DELETE NO ACTION
);
GO

CREATE TABLE SLA (
    SLAId              INT IDENTITY(1,1) PRIMARY KEY,
    ContratoId         INT NOT NULL,
    NombreSLA          VARCHAR(100) NOT NULL,
    TiempoRespuesta    INT NOT NULL,
    TiempoResolucion   INT NOT NULL,
    NivelCriticidad    VARCHAR(20) NOT NULL,
    Penalidad          DECIMAL(12,2) NULL,
    Estado             VARCHAR(20) NOT NULL DEFAULT 'Activo',
    Observaciones      VARCHAR(255) NULL,
    CONSTRAINT FK_SLA_ContratoServicio FOREIGN KEY (ContratoId)
        REFERENCES ContratoServicio(ContratoId) ON DELETE CASCADE
);
GO

CREATE TABLE DetalleTicket (
    DetalleId       INT IDENTITY(1,1) PRIMARY KEY,
    TicketId        INT NOT NULL,
    FechaDetalle    DATETIME NOT NULL DEFAULT GETDATE(),
    Comentario      VARCHAR(MAX) NOT NULL,
    UsuarioId       INT NOT NULL,
    EstadoAnterior  VARCHAR(20) NULL,
    EstadoNuevo     VARCHAR(20) NULL,
    VisibleCliente  BIT NOT NULL DEFAULT 1,
    DireccionIP     VARCHAR(50) NULL,
    CONSTRAINT FK_DetalleTicket_Ticket FOREIGN KEY (TicketId)
        REFERENCES Ticket(TicketId) ON DELETE CASCADE,
    CONSTRAINT FK_DetalleTicket_Usuario FOREIGN KEY (UsuarioId)
        REFERENCES Usuario(UsuarioId) ON DELETE NO ACTION
);
GO

CREATE TABLE MantenimientoPreventivo (
    PreventivoId     INT IDENTITY(1,1) PRIMARY KEY,
    ActivoId         INT NOT NULL,
    FechaProgramada  DATETIME NOT NULL,
    FechaRealizada   DATETIME NULL,
    TecnicoId        INT NOT NULL,
    Estado           VARCHAR(20) NOT NULL DEFAULT 'Programado',
    Resultado        VARCHAR(100) NULL,
    Observaciones    VARCHAR(255) NULL,
    CONSTRAINT FK_MantPreventivo_Activo FOREIGN KEY (ActivoId)
        REFERENCES ActivoTecnologico(ActivoId) ON DELETE NO ACTION,
    CONSTRAINT FK_MantPreventivo_Tecnico FOREIGN KEY (TecnicoId)
        REFERENCES Tecnico(TecnicoId) ON DELETE NO ACTION
);
GO

CREATE TABLE MantenimientoCorrectivo (
    CorrectivoId       INT IDENTITY(1,1) PRIMARY KEY,
    ActivoId           INT NOT NULL,
    TicketId           INT NOT NULL,
    FechaInicio        DATETIME NOT NULL DEFAULT GETDATE(),
    FechaFinalizacion  DATETIME NULL,
    TecnicoId          INT NOT NULL,
    Diagnostico        VARCHAR(MAX) NOT NULL,
    SolucionAplicada   VARCHAR(MAX) NULL,
    Estado             VARCHAR(20) NOT NULL DEFAULT 'En Proceso',
    CONSTRAINT FK_MantCorrectivo_Activo FOREIGN KEY (ActivoId)
        REFERENCES ActivoTecnologico(ActivoId) ON DELETE NO ACTION,
    CONSTRAINT FK_MantCorrectivo_Ticket FOREIGN KEY (TicketId)
        REFERENCES Ticket(TicketId) ON DELETE NO ACTION,
    CONSTRAINT FK_MantCorrectivo_Tecnico FOREIGN KEY (TecnicoId)
        REFERENCES Tecnico(TecnicoId) ON DELETE NO ACTION
);
GO

/* =========================================================================
   GRUPO 3 - Inventario y documentos
   ========================================================================= */

CREATE TABLE Inventario (
    InventarioId        INT IDENTITY(1,1) PRIMARY KEY,
    CodigoArticulo      VARCHAR(20) NOT NULL UNIQUE,
    NombreArticulo      VARCHAR(150) NOT NULL,
    Categoria           VARCHAR(100) NOT NULL,
    CantidadDisponible  INT NOT NULL DEFAULT 0,
    StockMinimo         INT NOT NULL DEFAULT 0,
    Ubicacion           VARCHAR(100) NULL,
    FechaActualizacion  DATETIME NOT NULL DEFAULT GETDATE(),
    Estado              VARCHAR(20) NOT NULL DEFAULT 'Activo'
);
GO

CREATE TABLE Repuesto (
    RepuestoId        INT IDENTITY(1,1) PRIMARY KEY,
    InventarioId      INT NOT NULL,
    NombreRepuesto    VARCHAR(150) NOT NULL,
    Marca             VARCHAR(50) NOT NULL,
    ModeloCompatible  VARCHAR(100) NULL,
    NumeroParte       VARCHAR(50) NULL,
    PrecioCosto       DECIMAL(12,2) NOT NULL DEFAULT 0,
    Estado            VARCHAR(20) NOT NULL DEFAULT 'Activo',
    Observaciones     VARCHAR(255) NULL,
    CONSTRAINT FK_Repuesto_Inventario FOREIGN KEY (InventarioId)
        REFERENCES Inventario(InventarioId) ON DELETE CASCADE
);
GO

CREATE TABLE UsoRepuesto (
    UsoRepuestoId      INT IDENTITY(1,1) PRIMARY KEY,
    TicketId           INT NOT NULL,
    RepuestoId         INT NOT NULL,
    CantidadUtilizada  INT NOT NULL DEFAULT 1,
    FechaUso           DATETIME NOT NULL DEFAULT GETDATE(),
    TecnicoId          INT NOT NULL,
    CostoTotal         DECIMAL(12,2) NOT NULL DEFAULT 0,
    Observaciones      VARCHAR(255) NULL,
    Estado             VARCHAR(20) NOT NULL DEFAULT 'Registrado',
    CONSTRAINT FK_UsoRepuesto_Ticket FOREIGN KEY (TicketId)
        REFERENCES Ticket(TicketId) ON DELETE NO ACTION,
    CONSTRAINT FK_UsoRepuesto_Repuesto FOREIGN KEY (RepuestoId)
        REFERENCES Repuesto(RepuestoId) ON DELETE NO ACTION,
    CONSTRAINT FK_UsoRepuesto_Tecnico FOREIGN KEY (TecnicoId)
        REFERENCES Tecnico(TecnicoId) ON DELETE NO ACTION
);
GO

CREATE TABLE Documento (
    DocumentoId       INT IDENTITY(1,1) PRIMARY KEY,
    ClienteId         INT NOT NULL,
    NombreDocumento   VARCHAR(150) NOT NULL,
    TipoDocumento     VARCHAR(50) NOT NULL,
    RutaArchivo       VARCHAR(255) NOT NULL,
    FechaSubida       DATETIME NOT NULL DEFAULT GETDATE(),
    UsuarioId         INT NOT NULL,
    VersionDocumento  VARCHAR(20) NOT NULL DEFAULT '1.0',
    Estado            VARCHAR(20) NOT NULL DEFAULT 'Activo',
    CONSTRAINT FK_Documento_Cliente FOREIGN KEY (ClienteId)
        REFERENCES Cliente(ClienteId) ON DELETE NO ACTION,
    CONSTRAINT FK_Documento_Usuario FOREIGN KEY (UsuarioId)
        REFERENCES Usuario(UsuarioId) ON DELETE NO ACTION
);
GO

CREATE TABLE Notificacion (
    NotificacionId    INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId         INT NOT NULL,
    Titulo            VARCHAR(150) NOT NULL,
    Mensaje           VARCHAR(500) NOT NULL,
    FechaEnvio        DATETIME NOT NULL DEFAULT GETDATE(),
    TipoNotificacion  VARCHAR(50) NOT NULL,
    Leida             BIT NOT NULL DEFAULT 0,
    Prioridad         VARCHAR(20) NOT NULL DEFAULT 'Media',
    Estado            VARCHAR(20) NOT NULL DEFAULT 'Activo',
    CONSTRAINT FK_Notificacion_Usuario FOREIGN KEY (UsuarioId)
        REFERENCES Usuario(UsuarioId) ON DELETE CASCADE
);
GO

/* =========================================================================
   GRUPO 4 - Seguridad y trazabilidad
   ========================================================================= */

CREATE TABLE HistorialAcceso (
    HistorialId       INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId         INT NOT NULL,
    FechaHoraIngreso  DATETIME NOT NULL DEFAULT GETDATE(),
    FechaHoraSalida   DATETIME NULL,
    DireccionIP       VARCHAR(50) NULL,
    Navegador         VARCHAR(100) NULL,
    SistemaOperativo  VARCHAR(100) NULL,
    Exitoso           BIT NOT NULL DEFAULT 1,
    Ubicacion         VARCHAR(100) NULL,
    CONSTRAINT FK_HistorialAcceso_Usuario FOREIGN KEY (UsuarioId)
        REFERENCES Usuario(UsuarioId) ON DELETE CASCADE
);
GO

CREATE TABLE AuditoriaSistema (
    AuditoriaId        INT IDENTITY(1,1) PRIMARY KEY,
    UsuarioId          INT NOT NULL,
    TablaAfectada      VARCHAR(100) NOT NULL,
    RegistroId         INT NOT NULL,
    AccionRealizada    VARCHAR(50) NOT NULL,
    ValoresAnteriores  VARCHAR(MAX) NULL,
    ValoresNuevos      VARCHAR(MAX) NULL,
    FechaHora          DATETIME NOT NULL DEFAULT GETDATE(),
    DireccionIP        VARCHAR(50) NULL,
    CONSTRAINT FK_AuditoriaSistema_Usuario FOREIGN KEY (UsuarioId)
        REFERENCES Usuario(UsuarioId) ON DELETE CASCADE
);
GO

/* =========================================================================
   USUARIO ADMINISTRADOR INICIAL
   Usuario: admin   |   Contraseña: Admin123
   (la contraseña se guarda cifrada con SHA256, nunca en texto plano)
   ========================================================================= */

INSERT INTO Usuario (NombreUsuario, ClaveHash, Correo, FechaCreacion, IntentosFallidos, Estado, Rol)
VALUES (
    'admin',
    '3b612c75a7b5048a435fb6ec81e52ff92d6d795a8b5a9c17070f6a63c97a53b2',
    'admin@techsolutionsti.com',
    GETDATE(),
    0,
    'Activo',
    'Administrador'
);
GO

PRINT '==================================================================';
PRINT 'Base de datos TechSolutionsTI creada correctamente.';
PRINT '25 tablas creadas. Usuario administrador inicial: admin / Admin123';
PRINT '==================================================================';
