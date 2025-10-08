using Microsoft.AspNetCore.Mvc;
using AzureStorageSolution.Models;
using AzureStorageSolution.Services;

namespace AzureStorageSolution.Controllers
{
    public class CustomersController : Controller
    {
        private readonly TableStorageService _tableStorageService;
        private readonly AzureFunctionsService _azureFunctionsService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<CustomersController> _logger;

        public CustomersController(
            TableStorageService tableStorageService, 
            AzureFunctionsService azureFunctionsService,
            IConfiguration configuration,
            ILogger<CustomersController> logger)
        {
            _tableStorageService = tableStorageService;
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
                    
                    IEnumerable<Customer> customers;
                    string dataSource;

                    if (useAzureFunctions)
                    {
                        var functionsHealthy = await _azureFunctionsService.IsHealthyAsync();
                        if (functionsHealthy)
                        {
                            customers = await _azureFunctionsService.GetCustomersViaFunctionsAsync();
                            dataSource = "Azure Functions API";
                            _logger.LogInformation("Retrieved customers via Azure Functions");
                        }
                        else
                        {
                            customers = await _tableStorageService.GetAllCustomersAsync();
                            dataSource = "Direct Azure Storage (Functions unavailable)";
                            _logger.LogWarning("Azure Functions unavailable, using direct storage");
                        }
                    }
                    else
                    {
                        customers = await _tableStorageService.GetAllCustomersAsync();
                        dataSource = "Direct Azure Storage";
                    }

                    ViewBag.DataSource = dataSource;
                    ViewBag.UseAzureFunctions = useAzureFunctions;
                    return View(customers);
                }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving customers");
                TempData["Error"] = "Error retrieving customers. Please try again.";
                return View(new List<Customer>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (ModelState.IsValid)
            {
                customer.PartitionKey = "Customer";
                customer.RowKey = Guid.NewGuid().ToString();
                customer.Timestamp = DateTimeOffset.UtcNow;
                
                // Ensure DateTime fields are UTC for Azure Table Storage
                customer.CreatedDate = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);
                
                // Convert DateOfBirth to UTC if it's unspecified (from form input)
                if (customer.DateOfBirth.Kind == DateTimeKind.Unspecified)
                {
                    customer.DateOfBirth = DateTime.SpecifyKind(customer.DateOfBirth, DateTimeKind.Utc);
                }
                
                await _tableStorageService.AddCustomerAsync(customer);
                TempData["Success"] = "Customer created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        public async Task<IActionResult> Details(string partitionKey, string rowKey)
        {
            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey))
            {
                return NotFound();
            }

            var customer = await _tableStorageService.GetCustomerAsync(partitionKey, rowKey);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        public async Task<IActionResult> Edit(string partitionKey, string rowKey)
        {
            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey))
            {
                return NotFound();
            }

            var customer = await _tableStorageService.GetCustomerAsync(partitionKey, rowKey);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Customer customer)
        {
            if (ModelState.IsValid)
            {
                // Ensure DateTime fields are UTC for Azure Table Storage
                if (customer.DateOfBirth.Kind == DateTimeKind.Unspecified)
                {
                    customer.DateOfBirth = DateTime.SpecifyKind(customer.DateOfBirth, DateTimeKind.Utc);
                }
                
                await _tableStorageService.UpdateCustomerAsync(customer);
                TempData["Success"] = "Customer updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        public async Task<IActionResult> Delete(string partitionKey, string rowKey)
        {
            if (string.IsNullOrEmpty(partitionKey) || string.IsNullOrEmpty(rowKey))
            {
                return NotFound();
            }

            var customer = await _tableStorageService.GetCustomerAsync(partitionKey, rowKey);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string partitionKey, string rowKey)
        {
            await _tableStorageService.DeleteCustomerAsync(partitionKey, rowKey);
            return RedirectToAction(nameof(Index));
        }
    }
}
