CREATE TABLE tblExamen
(
    idExamen    INT IDENTITY(1,1) PRIMARY KEY,
    Nombre      VARCHAR(255) NOT NULL,
    Descripcion VARCHAR(255) NULL
);
GO