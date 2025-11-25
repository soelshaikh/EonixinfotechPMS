using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eonixinfotech_Practical.Models
{
    public class Product : BaseEntity
    {
        [Required(ErrorMessage = "Product Number is required")]
        [Display(Name = "Product No")]
        public int ProductNo { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        [StringLength(100)]
        [Display(Name = "Product Name")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Cost Price is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Cost Price must be greater than 0")]
        [Display(Name = "Cost Price")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CostPrice { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        [Display(Name = "Qty")]
        public int Qty { get; set; }

        [Display(Name = "Sales Price")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SalesPrice { get; private set; }

        public void CalculateSalesPrice()
        {
            decimal priceWithMarkup = CostPrice * 1.225M;
            decimal priceWithVAT = priceWithMarkup * 1.10M;
            SalesPrice = Math.Round(priceWithVAT, 2);
        }

        public void SetSalesPrice(decimal salesPrice)
        {
            SalesPrice = salesPrice;
        }
    }
}