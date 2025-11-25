using Eonixinfotech_Practical.Models;

namespace Eonixinfotech_Practical.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<Product> GetProductByIdAsync(Guid id);
        Task<(bool Success, string Message)> CreateProductAsync(Product product);
        Task<(bool Success, string Message)> UpdateProductAsync(Product product);
        Task<(bool Success, string Message)> DeleteProductAsync(Guid id);
        Task<ProductStats> GetProductStatsAsync();
    }
}
