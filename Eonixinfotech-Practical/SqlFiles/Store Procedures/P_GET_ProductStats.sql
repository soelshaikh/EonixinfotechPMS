/***********************************************************************************************************************************      
Procedure Name : P_GET_ProductStats
Module        : Products
Created By    : Soel Shaikh       
Created Date  : 25 Nov 2025       
Modifications :      
------------------------------------------------------------------------------------------------------------------------------------      
Date          | Modified By       | Remarks      
------------------------------------------------------------------------------------------------------------------------------------      
***********************************************************************************************************************************/
ALTER PROCEDURE [dbo].[P_GET_ProductStats]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        COUNT(1) AS TotalProducts,
        SUM(Qty) AS TotalQty,
        SUM(CostPrice * Qty) AS TotalCostValue,
        SUM(SalesPrice * Qty) AS TotalSalesValue,
        AVG(CostPrice) AS AvgCostPrice,
        AVG(SalesPrice) AS AvgSalesPrice,
        MAX(SalesPrice) AS MaxSalesPrice,
        MIN(CostPrice) AS MinCostPrice
    FROM Products;
END
