using Microsoft.AspNetCore.Mvc;
using AzureStorageSolution.Models;
using AzureStorageSolution.Services;

namespace AzureStorageSolution.Controllers
{
    public class ApiDemoController : Controller
    {
        private readonly AzureFunctionsService _azureFunctionsService;
        private readonly TableStorageService _tableStorageService;
        private readonly ILogger<ApiDemoController> _logger;

        public ApiDemoController(
            AzureFunctionsService azureFunctionsService, 
            TableStorageService tableStorageService,
            ILogger<ApiDemoController> logger)
        {
            _azureFunctionsService = azureFunctionsService;
            _tableStorageService = tableStorageService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Compare data from Direct Azure Storage vs Azure Functions API
        /// </summary>
        public async Task<IActionResult> CompareDataSources()
        {
            try
            {
                // Check if Azure Functions are available
                var functionsHealthy = await _azureFunctionsService.IsHealthyAsync();
                
                var model = new
                {
                    FunctionsHealthy = functionsHealthy,
                    DirectCustomers = await _tableStorageService.GetAllCustomersAsync(),
                    FunctionsCustomers = functionsHealthy ? await _azureFunctionsService.GetCustomersViaFunctionsAsync() : new List<Customer>(),
                    FunctionsProducts = functionsHealthy ? await _azureFunctionsService.GetProductsViaFunctionsAsync() : new List<Product>(),
                    FunctionsOrders = functionsHealthy ? await _azureFunctionsService.GetOrdersViaFunctionsAsync() : new List<OrderMessage>(),
                    FunctionsLogs = functionsHealthy ? await _azureFunctionsService.GetLogsViaFunctionsAsync() : new List<LogFile>()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error comparing data sources");
                TempData["Error"] = $"Error accessing Azure Functions: {ex.Message}";
                return View();
            }
        }

        /// <summary>
        /// Demo: Create customer via Azure Functions API
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateCustomerViaApi([FromBody] Customer customer)
        {
            try
            {
                var functionsHealthy = await _azureFunctionsService.IsHealthyAsync();
                if (!functionsHealthy)
                {
                    return Json(new { success = false, message = "Azure Functions are not available" });
                }

                // Create customer via Azure Functions
                var createdCustomer = await _azureFunctionsService.CreateCustomerViaFunctionsAsync(customer);

                return Json(new { 
                    success = true, 
                    message = "Customer created via Azure Functions API",
                    customer = createdCustomer 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer via Azure Functions");
                return Json(new { 
                    success = false, 
                    message = $"Error: {ex.Message}" 
                });
            }
        }

        /// <summary>
        /// API endpoint that returns data from Azure Functions
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetCustomersFromFunctions()
        {
            try
            {
                var customers = await _azureFunctionsService.GetCustomersViaFunctionsAsync();
                
                // Debug logging
                _logger.LogInformation($"Retrieved {customers.Count} customers from Azure Functions");
                if (customers.Any())
                {
                    var first = customers[0];
                    _logger.LogInformation("First customer: FirstName='{FirstName}', LastName='{LastName}', Email='{Email}'", 
                        first.FirstName, first.LastName, first.Email);
                }
                
                return Json(customers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customers from Azure Functions");
                return StatusCode(500, new { error = ex.Message });
            }
        }

        /// <summary>
        /// Health check endpoint
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> HealthCheck()
        {
            var functionsHealthy = await _azureFunctionsService.IsHealthyAsync();
            
            return Json(new
            {
                WebApp = "Healthy",
                AzureFunctions = functionsHealthy ? "Healthy" : "Unavailable",
                Timestamp = DateTime.UtcNow
            });
        }
    }
}