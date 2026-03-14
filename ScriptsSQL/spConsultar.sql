CREATE PROCEDURE spConsultar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT idExamen,
           Nombre,
           Descripcion
    FROM tblExamen;
END
GO