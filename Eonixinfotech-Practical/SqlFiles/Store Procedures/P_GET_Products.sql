/***********************************************************************************************************************************      
Procedure Name : P_GET_Products
Module        : Products
Created By    : Soel Shaikh       
Created Date  : 25 Nov 2025       
Modifications :      
------------------------------------------------------------------------------------------------------------------------------------      
Date          | Modified By       | Remarks      
------------------------------------------------------------------------------------------------------------------------------------      
***********************************************************************************************************************************/
ALTER   PROCEDURE [dbo].[P_GET_Products]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        Id,
        ProductNo,
        ProductName,
        CostPrice,
        Qty,
        SalesPrice,
        CreatedDate,
        ModifiedDate
    FROM Products
    ORDER BY ProductNo;
END
