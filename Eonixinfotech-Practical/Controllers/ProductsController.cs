using Eonixinfotech_Practical.Models;
using Eonixinfotech_Practical.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eonixinfotech_Practical.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllProductsAsync();
            return View(products);
        }

        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(Product product)
        {
            ValidateProduct(product);

            if (!ModelState.IsValid)
                return View(product);

            var (success, message) = await _productService.CreateProductAsync(product);

            if (success)
            {
                TempData["Success"] = message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", message);
            return View(product);
        }

        [Authorize]
        public async Task<IActionResult> Edit(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(Guid id, Product product)
        {
            if (id != product.Id)
                return NotFound();

            ValidateProduct(product);

            if (!ModelState.IsValid)
                return View(product);

            var (success, message) = await _productService.UpdateProductAsync(product);

            if (success)
            {
                TempData["Success"] = message;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", message);
            return View(product);
        }

        [Authorize]
        public async Task<IActionResult> Delete(Guid id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var (success, message) = await _productService.DeleteProductAsync(id);

            if (success)
                TempData["Success"] = message;
            else
                TempData["Error"] = message;

            return RedirectToAction(nameof(Index));
        }

        [AllowAnonymous] 
        public async Task<IActionResult> Stats()
        {
            var stats = await _productService.GetProductStatsAsync();

            if (stats == null)
            {
                TempData["Error"] = "No statistics available.";
                return RedirectToAction("Index");
            }

            return View(stats);
        }

        private void ValidateProduct(Product product)
        {
            if (product.ProductNo <= 0)
                ModelState.AddModelError("ProductNo", "Product Number must be a positive number greater than 0.");

            if (string.IsNullOrWhiteSpace(product.ProductName))
                ModelState.AddModelError("ProductName", "Product Name is required.");

            if (product.CostPrice <= 0)
                ModelState.AddModelError("CostPrice", "Cost Price must be a positive decimal number.");

            if (product.Qty <= 0)
                ModelState.AddModelError("Qty", "Quantity must be a positive number.");
        }
    }
}