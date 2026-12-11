USE BD_GestionB2B_Final;
GO

ALTER PROCEDURE dbo.sp_RegistrarOperacionCorrelativa
    @Descripcion VARCHAR(200),
    @IdCliente INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRAN;

        -- Validar la descripción
        IF @Descripcion IS NULL
           OR LTRIM(RTRIM(@Descripcion)) = ''
        BEGIN
            THROW 50001, 'La descripción es obligatoria.', 1;
        END;

        -- Validar que el cliente exista y esté activo
        IF @IdCliente IS NOT NULL
        BEGIN
            IF NOT EXISTS (
                SELECT 1
                FROM Clientes WITH (UPDLOCK, HOLDLOCK)
                WHERE IdCliente = @IdCliente
                AND Activo = 1
            )
            BEGIN
                THROW 50002, 'El cliente no existe o está inactivo.', 1;
            END;
        END;
        

        -- Obtener el siguiente número correlativo
        DECLARE @SiguienteNum BIGINT;

        SELECT @SiguienteNum = ISNULL(
            MAX(TRY_CONVERT(BIGINT,
                SUBSTRING(CodigoOperacion, 4, 12))), 0) + 1
        FROM Operaciones WITH (UPDLOCK, HOLDLOCK)
        WHERE CodigoOperacion LIKE 'OP-%';

        -- Comprobar el límite del código
        IF @SiguienteNum > 999999999999
        BEGIN
            THROW 50003, 'Se alcanzó el límite de códigos.', 1;
        END;

        -- Generar el código sin limitarlo a tres dígitos
        DECLARE @Codigo VARCHAR(15);

        SET @Codigo = 'OP-' +
            CASE
                WHEN @SiguienteNum < 1000
                THEN RIGHT('000' +
                     CAST(@SiguienteNum AS VARCHAR(12)), 3)
                ELSE CAST(@SiguienteNum AS VARCHAR(12))
            END;

        -- Registrar la operación
        INSERT INTO Operaciones
            (CodigoOperacion, Descripcion, IdCliente, Estado)
        VALUES
            (@Codigo, @Descripcion, @IdCliente, 'Activa');

        COMMIT TRAN;

        SELECT @Codigo AS CodigoGenerado;

    END TRY
    BEGIN CATCH

        IF @@TRANCOUNT > 0
            ROLLBACK TRAN;

        THROW;

    END CATCH;
END;
GO
