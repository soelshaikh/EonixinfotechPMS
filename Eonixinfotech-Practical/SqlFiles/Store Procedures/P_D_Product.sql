/***********************************************************************************************************************************      
Procedure Name : P_D_Product
Module        : Products
Created By    : Soel Shaikh       
Created Date  : 25 Nov 2025       
Modifications :      
------------------------------------------------------------------------------------------------------------------------------------      
Date          | Modified By       | Remarks      
------------------------------------------------------------------------------------------------------------------------------------      
***********************************************************************************************************************************/
ALTER PROCEDURE [dbo].[P_D_Product] (
	@Id UNIQUEIDENTIFIER
	,@Result INT OUTPUT
	,@Message NVARCHAR(255) OUTPUT
	)
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		BEGIN TRANSACTION;

		IF NOT EXISTS (
				SELECT 1
				FROM Products
				WHERE Id = @Id
				)
		BEGIN
			SET @Result = 0;
			SET @Message = 'Product not found';

			ROLLBACK TRANSACTION;

			RETURN;
		END

		DELETE
		FROM Products
		WHERE Id = @Id;

		SET @Result = 1;
		SET @Message = 'Product deleted successfully';

		COMMIT TRANSACTION;
	END TRY

	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION;

		SET @Result = 0;
		SET @Message = ERROR_MESSAGE();
	END CATCH
END
