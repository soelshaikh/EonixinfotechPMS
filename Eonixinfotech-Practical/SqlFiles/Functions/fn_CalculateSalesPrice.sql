/***********************************************************************************************************************************      
Procedure Name : fn_CalculateSalesPrice
Module        : Products
Created By    : Soel Shaikh       
Created Date  : 25 Nov 2025       
Modifications :      
------------------------------------------------------------------------------------------------------------------------------------      
Date          | Modified By       | Remarks      
------------------------------------------------------------------------------------------------------------------------------------      
***********************************************************************************************************************************/
ALTER   FUNCTION [dbo].[fn_CalculateSalesPrice]
(
    @CostPrice DECIMAL(18,2)
)
RETURNS DECIMAL(18,2)
AS
BEGIN
    DECLARE @SalesPrice DECIMAL(18,2);
    SET @SalesPrice = @CostPrice * 1.225 * 1.10;
    RETURN ROUND(@SalesPrice, 2);
END
