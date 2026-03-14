CREATE PROCEDURE spActualizar
    @idExamen    INT,
    @Nombre      VARCHAR(255),
    @Descripcion VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM tblExamen WHERE idExamen = @idExamen)
        BEGIN
            SELECT -1 AS CodigoRetorno, 'El registro no existe' AS DescripcionRetorno;
            RETURN;
        END

        UPDATE tblExamen
        SET Nombre      = @Nombre,
            Descripcion = @Descripcion
        WHERE idExamen = @idExamen;

        SELECT 0 AS CodigoRetorno, 'Registro actualizado correctamente' AS DescripcionRetorno;
    END TRY
    BEGIN CATCH
        SELECT -1 AS CodigoRetorno, ERROR_MESSAGE() AS DescripcionRetorno;
    END CATCH
END
GO