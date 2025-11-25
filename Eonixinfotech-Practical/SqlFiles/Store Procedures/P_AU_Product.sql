/***********************************************************************************************************************************      
Procedure Name : P_AU_Product
Module        : Products
Created By    : Soel Shaikh       
Created Date  : 25 Nov 2025       
Modifications :      
------------------------------------------------------------------------------------------------------------------------------------      
Date          | Modified By       | Remarks      
------------------------------------------------------------------------------------------------------------------------------------      
***********************************************************************************************************************************/
ALTER PROCEDURE [dbo].[P_AU_Product] (
	@Id UNIQUEIDENTIFIER = NULL
	,@ProductNo INT
	,@ProductName NVARCHAR(100)
	,@CostPrice DECIMAL(18, 2)
	,@Qty INT
	,@Result INT OUTPUT
	,@Message NVARCHAR(255) OUTPUT
	)
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		BEGIN TRANSACTION;

		DECLARE @SalesPrice DECIMAL(18, 2);

		SET @SalesPrice = dbo.fn_CalculateSalesPrice(@CostPrice);

		-- INSERT
		IF @Id IS NULL
		BEGIN
			IF EXISTS (
					SELECT 1
					FROM Products
					WHERE ProductNo = @ProductNo
					)
			BEGIN
				SET @Result = 0;
				SET @Message = 'Product Number already exists';

				ROLLBACK TRANSACTION;

				RETURN;
			END

			INSERT INTO Products (
				ProductNo
				,ProductName
				,CostPrice
				,Qty
				,SalesPrice
				)
			VALUES (
				@ProductNo
				,@ProductName
				,@CostPrice
				,@Qty
				,@SalesPrice
				);

			SET @Result = 1;
			SET @Message = 'Product added successfully';

			COMMIT TRANSACTION;

			RETURN;
		END

		-- UPDATE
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

		IF EXISTS (
				SELECT 1
				FROM Products
				WHERE ProductNo = @ProductNo
					AND Id != @Id
				)
		BEGIN
			SET @Result = 0;
			SET @Message = 'Product Number already exists';

			ROLLBACK TRANSACTION;

			RETURN;
		END

		UPDATE Products
		SET ProductNo = @ProductNo
			,ProductName = @ProductName
			,CostPrice = @CostPrice
			,Qty = @Qty
			,SalesPrice = @SalesPrice
			,ModifiedDate = GETDATE()
		WHERE Id = @Id;

		SET @Result = 1;
		SET @Message = 'Product updated successfully';

		COMMIT TRANSACTION;
	END TRY

	BEGIN CATCH
		IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION;

		SET @Result = 0;
		SET @Message = ERROR_MESSAGE();
	END CATCH
END
