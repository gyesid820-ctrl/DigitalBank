Create database DigitalBank;
use DigitalBank;

Create table usuario
(
	idUsuario int primary key identity(1,1),
	nombre varchar(100),
	fechaNacimiento datetime,
	sexo varchar(1),
);
GO

CREATE PROCEDURE dbo.sp_Usuario_CRUD
    @Operacion       VARCHAR(10),
    @Id              INT           = NULL,
    @Nombre          VARCHAR(100)  = NULL,
    @FechaNacimiento DATE          = NULL,
    @Sexo            CHAR(1)       = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY

        SET @Operacion = UPPER(LTRIM(RTRIM(@Operacion)));

        IF @Operacion = 'INSERT'
        BEGIN
            IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
                RAISERROR('El nombre es obligatorio.', 16, 1);

            IF @FechaNacimiento IS NULL OR @FechaNacimiento > CAST(GETDATE() AS DATE)
                RAISERROR('La fecha de nacimiento es obligatoria y no puede ser futura.', 16, 1);

            IF @Sexo IS NULL OR @Sexo NOT IN ('M', 'F')
                RAISERROR('El sexo debe ser M o F.', 16, 1);

            INSERT INTO dbo.Usuario (Nombre, FechaNacimiento, Sexo)
            VALUES (LTRIM(RTRIM(@Nombre)), @FechaNacimiento, @Sexo);

            SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
        END

        ELSE IF @Operacion = 'UPDATE'
        BEGIN
            IF @Id IS NULL
                RAISERROR('El Id es obligatorio para modificar.', 16, 1);

            IF @Nombre IS NULL OR LTRIM(RTRIM(@Nombre)) = ''
                RAISERROR('El nombre es obligatorio.', 16, 1);

            IF @FechaNacimiento IS NULL OR @FechaNacimiento > CAST(GETDATE() AS DATE)
                RAISERROR('La fecha de nacimiento es obligatoria y no puede ser futura.', 16, 1);

            IF @Sexo IS NULL OR @Sexo NOT IN ('M', 'F')
                RAISERROR('El sexo debe ser M o F.', 16, 1);

            UPDATE dbo.Usuario
            SET Nombre          = LTRIM(RTRIM(@Nombre)),
                FechaNacimiento = @FechaNacimiento,
                Sexo            = @Sexo
            WHERE idUsuario = @Id;

            IF @@ROWCOUNT = 0
                RAISERROR('No existe un usuario con ese Id.', 16, 1);
        END

        ELSE IF @Operacion = 'SELECT'
        BEGIN
            SELECT idUsuario, Nombre, FechaNacimiento, Sexo
            FROM dbo.Usuario
            WHERE (@Id IS NULL OR idUsuario = @Id)
            ORDER BY idUsuario;
        END

        ELSE IF @Operacion = 'DELETE'
        BEGIN
            IF @Id IS NULL
                RAISERROR('El Id es obligatorio para eliminar.', 16, 1);

            DELETE FROM dbo.Usuario
            WHERE idUsuario = @Id;

            IF @@ROWCOUNT = 0
                RAISERROR('No existe un usuario con ese Id.', 16, 1);
        END

        ELSE
        BEGIN
            RAISERROR('Operación no válida. Use INSERT, UPDATE, SELECT o DELETE.', 16, 1);
        END

    END TRY
    BEGIN CATCH
        DECLARE @Mensaje   NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @Severidad INT            = ERROR_SEVERITY();
        DECLARE @Estado    INT            = ERROR_STATE();

        RAISERROR(@Mensaje, @Severidad, @Estado);
    END CATCH
END
GO