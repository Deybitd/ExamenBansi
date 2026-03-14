CREATE PROCEDURE spAgregar
    @Nombre      VARCHAR(255),
    @Descripcion VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        INSERT INTO tblExamen (Nombre, Descripcion)
        VALUES (@Nombre, @Descripcion);

        SELECT 0 AS CodigoRetorno, 'Registro agregado correctamente' AS DescripcionRetorno;
    END TRY
    BEGIN CATCH
        SELECT -1 AS CodigoRetorno, ERROR_MESSAGE() AS DescripcionRetorno;
    END CATCH
END
GO