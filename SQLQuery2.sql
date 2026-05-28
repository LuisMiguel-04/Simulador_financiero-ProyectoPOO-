CREATE TABLE Usuarios(
	IdUsuario INT IDENTITY (1,1) PRIMARY KEY,
	NombreUsuario VARCHAR(50) NOT NULL,
	Email VARCHAR(100) NOT NULL UNIQUE,
	Contraseña VARCHAR(100) NOT NULL,
	Activo BIT NOT NULL DEFAULT 1,
	FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
	UltimoAcceso DATETIME NULL
);
GO

CREATE TABLE Clientes(
	IdCliente INT IDENTITY(1,1) PRIMARY KEY,
	Codigo VARCHAR(10) NOT NULL UNIQUE,
	Nombres VARCHAR(100) NOT NULL,
	Apellidos VARCHAR(100) NOT NULL,
	Email VARCHAR(100) NULL,
	Telefono VARCHAR(20) NULL,
	PerfilRiesgo    VARCHAR(15)   NOT NULL DEFAULT 'MODERADO'
                    CONSTRAINT CK_Clientes_Perfil
                    CHECK (PerfilRiesgo IN ('CONSERVADOR', 'MODERADO', 'AGRESIVO')),
    FechaRegistro   DATETIME      NOT NULL DEFAULT GETDATE(),
    Activo          BIT           NOT NULL DEFAULT 1
);
GO

CREATE TABLE TiposCuenta (
    IdTipo      INT         IDENTITY(1,1) PRIMARY KEY,
    Codigo      VARCHAR(5)  NOT NULL UNIQUE,   -- 'AHO', 'CTE', 'INV'
    Nombre      VARCHAR(40) NOT NULL,
    Descripcion VARCHAR(200) NULL
);
GO

CREATE TABLE Cuentas (
    IdCuenta        INT             IDENTITY(1,1) PRIMARY KEY,
    NumeroCuenta    VARCHAR(10)     NOT NULL UNIQUE,   -- 'AHO-001'
    IdCliente       INT             NOT NULL,
    IdTipo          INT             NOT NULL,
    Saldo           DECIMAL(18,2)   NOT NULL DEFAULT 0.00,
    TasaInteres     DECIMAL(6,4)    NULL,   -- ej: 0.0200 = 2%. Solo CuentaAhorro
    LimiteSobregiro DECIMAL(18,2)   NULL,   -- Solo CuentaCorriente
    IdMercado       INT             NULL,   -- Solo CuentaInversion
    CantidadActivos INT             NULL DEFAULT 0, -- Solo CuentaInversion
    FechaApertura   DATETIME        NOT NULL DEFAULT GETDATE(),
    Activa          BIT             NOT NULL DEFAULT 1,
 
    CONSTRAINT FK_Cuentas_Cliente FOREIGN KEY (IdCliente) REFERENCES Clientes(IdCliente),
    CONSTRAINT FK_Cuentas_Tipo    FOREIGN KEY (IdTipo)    REFERENCES TiposCuenta(IdTipo),
    CONSTRAINT CK_Cuentas_Saldo   CHECK (Saldo >= -9999999.99)
);
GO

CREATE TABLE Mercados (
    IdMercado           INT             IDENTITY(1,1) PRIMARY KEY,
    NombreActivo        VARCHAR(50)     NOT NULL,
    PrecioInicial       DECIMAL(18,2)   NOT NULL,
    PrecioActual        DECIMAL(18,2)   NOT NULL,
    VariacionMaxima     DECIMAL(5,4)    NOT NULL DEFAULT 0.08, -- 8% por defecto
    CicloActual         INT             NOT NULL DEFAULT 0,
    FechaUltimoCiclo    DATETIME        NULL,
    Activo              BIT             NOT NULL DEFAULT 1
);
GO

CREATE TABLE HistorialMercado (
    IdHistorial     INT             IDENTITY(1,1) PRIMARY KEY,
    IdMercado       INT             NOT NULL,
    Ciclo           INT             NOT NULL,
    Precio          DECIMAL(18,2)   NOT NULL,
    TasaVariacion   DECIMAL(8,4)    NULL,   -- % de cambio respecto al ciclo anterior
    Fecha           DATETIME        NOT NULL DEFAULT GETDATE(),
 
    CONSTRAINT FK_HistMercado_Mercado FOREIGN KEY (IdMercado) REFERENCES Mercados(IdMercado)
);
GO


CREATE TABLE TiposTransaccion (
    IdTipoTx    INT         IDENTITY(1,1) PRIMARY KEY,
    Codigo      VARCHAR(10) NOT NULL UNIQUE,
    Nombre      VARCHAR(40) NOT NULL,
    Signo       CHAR(1)     NOT NULL  -- '+' o '-'
                CONSTRAINT CK_TiposTx_Signo CHECK (Signo IN ('+', '-'))
);
GO

CREATE TABLE Transacciones (
    IdTransaccion   INT             IDENTITY(1,1) PRIMARY KEY,
    IdCuenta        INT             NOT NULL,
    IdTipoTx        INT             NOT NULL,
    Monto           DECIMAL(18,2)   NOT NULL,
    CONSTRAINT CK_Tx_Monto CHECK (Monto > 0),  -- Siempre positivo; el signo va en TiposTx
 
    SaldoAntes      DECIMAL(18,2)   NOT NULL,   -- Saldo antes de esta transacción
    SaldoDespues    DECIMAL(18,2)   NOT NULL,   -- Saldo resultante
    Concepto        VARCHAR(200)    NOT NULL,
    Fecha           DATETIME        NOT NULL DEFAULT GETDATE(),
 
    CONSTRAINT FK_Tx_Cuenta FOREIGN KEY (IdCuenta) REFERENCES Cuentas(IdCuenta),
    CONSTRAINT FK_Tx_Tipo   FOREIGN KEY (IdTipoTx) REFERENCES TiposTransaccion(IdTipoTx)
);
GO

CREATE TABLE Metas (
    IdMeta              INT             IDENTITY(1,1) PRIMARY KEY,
    IdCuenta            INT             NOT NULL,
    Descripcion         VARCHAR(100)    NOT NULL,   -- ej: "Comprar un carro"
    MontoObjetivo       DECIMAL(18,2)   NOT NULL,
    PlazoMeses          INT             NOT NULL,
    DepositoMensual     DECIMAL(18,2)   NOT NULL,
    TasaPeriodo         DECIMAL(6,4)    NOT NULL DEFAULT 0.00,
    SaldoInicialSim     DECIMAL(18,2)   NOT NULL,   -- Saldo al momento de crear la meta
 
    -- Resultado de la simulación (se llena al ejecutar)
    MetaAlcanzada       BIT             NULL,
    CiclosNecesarios    INT             NULL,       -- NULL si no se alcanzó
    SaldoFinalSim       DECIMAL(18,2)   NULL,
    DepositoSugerido    DECIMAL(18,2)   NULL,       -- calcularDepositoNecesario()
 
    EstadoMeta          VARCHAR(15)     NOT NULL DEFAULT 'PENDIENTE'
                        CONSTRAINT CK_Metas_Estado
                        CHECK (EstadoMeta IN ('PENDIENTE', 'SIMULADA', 'ALCANZADA', 'CANCELADA')),
 
    FechaCreacion       DATETIME        NOT NULL DEFAULT GETDATE(),
    FechaSimulacion     DATETIME        NULL,
 
    CONSTRAINT FK_Metas_Cuenta FOREIGN KEY (IdCuenta) REFERENCES Cuentas(IdCuenta)
);
GO

CREATE TABLE CiclosMeta (
    IdCiclo         INT             IDENTITY(1,1) PRIMARY KEY,
    IdMeta          INT             NOT NULL,
    NumeroCiclo     INT             NOT NULL,   -- 1, 2, 3... hasta PlazoMeses
    SaldoCiclo      DECIMAL(18,2)   NOT NULL,
    InteresAplicado DECIMAL(18,2)   NOT NULL DEFAULT 0.00,
 
    CONSTRAINT FK_CiclosMeta_Meta FOREIGN KEY (IdMeta) REFERENCES Metas(IdMeta)
);
GO

IF OBJECT_ID('LogAccesos', 'U') IS NOT NULL DROP TABLE LogAccesos;
GO
 
CREATE TABLE LogAccesos (
    IdLog       INT         IDENTITY(1,1) PRIMARY KEY,
    IdUsuario   INT         NOT NULL,
    Fecha       DATETIME    NOT NULL DEFAULT GETDATE(),
    Exitoso     BIT         NOT NULL,           -- 1=ok, 0=fallido
    Detalle     VARCHAR(100) NULL,              -- 'Login exitoso' o 'Contraseña incorrecta'
 
    CONSTRAINT FK_Log_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
);
GO

