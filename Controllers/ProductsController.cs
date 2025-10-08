using Microsoft.AspNetCore.Mvc;
using AzureStorageSolution.Models;
using AzureStorageSolution.Services;

namespace AzureStorageSolution.Controllers
{
    public class ProductsController : Controller
    {
        private readonly BlobStorageService _blobStorageService;
        private readonly AzureFunctionsService _azureFunctionsService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            BlobStorageService blobStorageService,
            AzureFunctionsService azureFunctionsService,
            IConfiguration configuration,
            ILogger<ProductsController> logger)
        {
            _blobStorageService = blobStorageService;
            _azureFunctionsService = azureFunctionsService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Try Azure Functions first, fallback to direct storage
                var useAzureFunctions = _configuration.GetValue<bool>("Features:UseAzureFunctions", false);
                
                IEnumerable<Product> products;
                string dataSource;

                if (useAzureFunctions)
                {
                    var functionsHealthy = await _azureFunctionsService.IsHealthyAsync();
                    if (functionsHealthy)
                    {
                        products = await _azureFunctionsService.GetProductsViaFunctionsAsync();
                        dataSource = "Azure Functions API";
                        _logger.LogInformation("Retrieved products via Azure Functions");
                    }
                    else
                    {
                        products = await _blobStorageService.GetAllProductsAsync();
                        dataSource = "Direct Azure Storage (Functions unavailable)";
                        _logger.LogWarning("Azure Functions unavailable, using direct storage");
                    }
                }
                else
                {
                    products = await _blobStorageService.GetAllProductsAsync();
                    dataSource = "Direct Azure Storage";
                }

                ViewBag.DataSource = dataSource;
                ViewBag.UseAzureFunctions = useAzureFunctions;
                return View(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products");
                TempData["Error"] = "Error retrieving products. Please try again.";
                return View(new List<Product>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile imageFile)
        {
            if (ModelState.IsValid && imageFile != null && imageFile.Length > 0)
            {
                product.Id = Guid.NewGuid().ToString();
                product.UploadDate = DateTime.UtcNow;
                
                var imageUrl = await _blobStorageService.UploadProductImageAsync(imageFile, product);
                product.ImageUrl = imageUrl;
                
                TempData["Success"] = "Product uploaded successfully!";
                return RedirectToAction(nameof(Index));
            }
            
            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError("ImageFile", "Please select an image file.");
            }
            
            return View(product);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var product = await _blobStorageService.GetProductAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var product = await _blobStorageService.GetProductAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _blobStorageService.DeleteProductAsync(id);
            TempData["Success"] = "Product deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
