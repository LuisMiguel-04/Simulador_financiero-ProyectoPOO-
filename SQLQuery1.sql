CREATE TABLE LogAccesos (
    IdLog       INT         IDENTITY(1,1) PRIMARY KEY,
    IdUsuario   INT         NOT NULL,
    Fecha       DATETIME    NOT NULL DEFAULT GETDATE(),
    Exitoso     BIT         NOT NULL,           -- 1=ok, 0=fallido
    Detalle     VARCHAR(100) NULL,              -- 'Login exitoso' o 'Contraseña incorrecta'
 
    CONSTRAINT FK_Log_Usuario FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
);
GO