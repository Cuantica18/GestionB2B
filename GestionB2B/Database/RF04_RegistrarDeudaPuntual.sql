USE BD_GestionB2B_Final;
GO

CREATE OR ALTER PROCEDURE dbo.sp_RegistrarDeudaPuntual
    @IdOperacion INT,
    @IdConcepto INT,
    @ConfirmarDuplicado BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY

        BEGIN TRANSACTION;

        -- 1. Validar la operación
        IF NOT EXISTS (
            SELECT 1
            FROM Operaciones WITH (UPDLOCK, HOLDLOCK)
            WHERE IdOperacion = @IdOperacion
            AND Estado = 'Activa'
        )
        BEGIN
            THROW 50010,
                'La operación no existe o está cerrada.', 1;
        END;

        -- 2. Obtener la tarifa vigente
        DECLARE @Monto DECIMAL(10,2);

        SELECT @Monto = MontoBase
        FROM ConceptosCobro WITH (UPDLOCK, HOLDLOCK)
        WHERE IdConcepto = @IdConcepto
        AND Activo = 1
        AND EsMensual = 0;

        -- 3. Validar el concepto de cobro
        IF @Monto IS NULL OR @Monto <= 0
        BEGIN
            THROW 50011,
                'El concepto no es válido para un cobro puntual.', 1;
        END;

        -- 4. Comprobar posibles cobros duplicados
        IF ISNULL(@ConfirmarDuplicado, 0) = 0
        AND EXISTS (
            SELECT 1
            FROM Deudas WITH (UPDLOCK, HOLDLOCK)
            WHERE IdOperacion = @IdOperacion
            AND IdConcepto = @IdConcepto
            AND Periodo = 'Puntual'
        )
        BEGIN
            THROW 50012,
                'Ya existe un cobro por este concepto para la operación.', 1;
        END;

        -- 5. Registrar la deuda
        INSERT INTO Deudas
            (IdOperacion, IdConcepto, Periodo, Monto, Estado)
        VALUES
            (@IdOperacion, @IdConcepto, 'Puntual',
             @Monto, 'Pendiente');

        COMMIT TRANSACTION;

        SELECT CAST(1 AS BIT) AS Registrado;

    END TRY
    BEGIN CATCH

        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;

    END CATCH;
END;
GO