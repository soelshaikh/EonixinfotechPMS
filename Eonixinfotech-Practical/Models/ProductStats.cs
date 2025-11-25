namespace Eonixinfotech_Practical.Models
{
    public class ProductStats
    {
        public int TotalProducts { get; set; }
        public int? TotalQty { get; set; }
        public decimal? TotalCostValue { get; set; }
        public decimal? TotalSalesValue { get; set; }
        public decimal? AvgCostPrice { get; set; }
        public decimal? AvgSalesPrice { get; set; }
        public decimal? MaxSalesPrice { get; set; }
        public decimal? MinCostPrice { get; set; }
    }
}